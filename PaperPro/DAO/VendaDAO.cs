using System;
using System.Collections.Generic;
using System.Data;
using MySqlConnector;
using PaperPro.Database;

namespace PaperPro.DAO
{
    public class ItemVenda
    {
        public int IdProduto { get; set; }
        public int Quantidade { get; set; }
    }

    public class VendaDAO
    {
        public DataTable ListarClientes()
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                string sql = @"
                    SELECT id_cliente, nome
                    FROM clientes
                    WHERE ativo = 1
                    ORDER BY nome";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(comando))
                {
                    DataTable tabela = new DataTable();
                    adapter.Fill(tabela);
                    return tabela;
                }
            }
        }

        public DataTable ListarProdutos()
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                string sql = @"
                    SELECT
                        p.id_produto,
                        p.nome,
                        p.preco_venda,
                        e.quantidade AS estoque
                    FROM produtos p
                    INNER JOIN estoque e
                        ON p.id_produto = e.id_produto
                    WHERE p.ativo = 1
                    ORDER BY p.nome";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(comando))
                {
                    DataTable tabela = new DataTable();
                    adapter.Fill(tabela);
                    return tabela;
                }
            }
        }

        public int FinalizarVenda(
            int? idCliente,
            int idUsuario,
            string formaPagamento,
            decimal desconto,
            List<ItemVenda> itens)
        {
            string[] formasPermitidas =
            {
                "DINHEIRO",
                "PIX",
                "CARTAO_CREDITO",
                "CARTAO_DEBITO",
                "OUTRO"
            };

            if (Array.IndexOf(formasPermitidas, formaPagamento) < 0)
                throw new Exception("Forma de pagamento inválida.");

            if (itens == null || itens.Count == 0)
                throw new Exception("Adicione pelo menos um produto à venda.");

            if (desconto < 0)
                throw new Exception("O desconto não pode ser negativo.");

            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                using (MySqlTransaction transacao = conexao.BeginTransaction())
                {
                    try
                    {
                        decimal subtotalVenda = 0;

                        // Evita produtos repetidos na lista.
                        HashSet<int> produtosAdicionados = new HashSet<int>();

                        foreach (ItemVenda item in itens)
                        {
                            if (item.IdProduto <= 0 || item.Quantidade <= 0)
                                throw new Exception("Produto ou quantidade inválida.");

                            if (!produtosAdicionados.Add(item.IdProduto))
                                throw new Exception(
                                    "O mesmo produto foi adicionado mais de uma vez.");

                            string sqlProduto = @"
                                SELECT p.preco_venda, e.quantidade
                                FROM produtos p
                                INNER JOIN estoque e
                                    ON p.id_produto = e.id_produto
                                WHERE p.id_produto = @idProduto
                                  AND p.ativo = 1
                                FOR UPDATE";

                            decimal preco;
                            int estoqueAtual;

                            using (MySqlCommand comando = new MySqlCommand(
                                sqlProduto, conexao, transacao))
                            {
                                comando.Parameters.AddWithValue(
                                    "@idProduto", item.IdProduto);

                                using (MySqlDataReader leitor = comando.ExecuteReader())
                                {
                                    if (!leitor.Read())
                                        throw new Exception("Produto não encontrado.");

                                    preco = leitor.GetDecimal("preco_venda");
                                    estoqueAtual = leitor.GetInt32("quantidade");
                                }
                            }

                            if (item.Quantidade > estoqueAtual)
                            {
                                throw new Exception(
                                    "Estoque insuficiente para o produto ID " +
                                    item.IdProduto + ".");
                            }

                            subtotalVenda += preco * item.Quantidade;
                        }

                        if (desconto > subtotalVenda)
                            throw new Exception(
                                "O desconto não pode ser maior que o valor da venda.");

                        decimal valorTotal = subtotalVenda - desconto;

                        // Registra a venda.
                        string sqlVenda = @"
                            INSERT INTO vendas
                            (
                                id_cliente,
                                id_usuario,
                                valor_total,
                                desconto,
                                forma_pagamento,
                                status
                            )
                            VALUES
                            (
                                @idCliente,
                                @idUsuario,
                                @valorTotal,
                                @desconto,
                                @formaPagamento,
                                'FINALIZADA'
                            )";

                        int idVenda;

                        using (MySqlCommand comando = new MySqlCommand(
                            sqlVenda, conexao, transacao))
                        {
                            comando.Parameters.AddWithValue(
                                "@idCliente",
                                idCliente.HasValue
                                    ? idCliente.Value
                                    : DBNull.Value);

                            comando.Parameters.AddWithValue(
                                "@idUsuario", idUsuario);

                            comando.Parameters.AddWithValue(
                                "@valorTotal", valorTotal);

                            comando.Parameters.AddWithValue(
                                "@desconto", desconto);

                            comando.Parameters.AddWithValue(
                                "@formaPagamento", formaPagamento);

                            comando.ExecuteNonQuery();
                        }

                        idVenda = Convert.ToInt32(
                            new MySqlCommand(
                                "SELECT LAST_INSERT_ID()",
                                conexao,
                                transacao
                            ).ExecuteScalar());

                        // Registra os itens, atualiza estoque e grava movimentações.
                        foreach (ItemVenda item in itens)
                        {
                            decimal preco;
                            int saldoAnterior;

                            string sqlConsulta = @"
                                SELECT p.preco_venda, e.quantidade
                                FROM produtos p
                                INNER JOIN estoque e
                                    ON p.id_produto = e.id_produto
                                WHERE p.id_produto = @idProduto
                                FOR UPDATE";

                            using (MySqlCommand comando = new MySqlCommand(
                                sqlConsulta, conexao, transacao))
                            {
                                comando.Parameters.AddWithValue(
                                    "@idProduto", item.IdProduto);

                                using (MySqlDataReader leitor = comando.ExecuteReader())
                                {
                                    leitor.Read();
                                    preco = leitor.GetDecimal("preco_venda");
                                    saldoAnterior = leitor.GetInt32("quantidade");
                                }
                            }

                            decimal subtotalItem = preco * item.Quantidade;
                            int saldoPosterior = saldoAnterior - item.Quantidade;

                            string sqlItem = @"
                                INSERT INTO itens_venda
                                (
                                    id_venda,
                                    id_produto,
                                    quantidade,
                                    preco_unitario,
                                    subtotal
                                )
                                VALUES
                                (
                                    @idVenda,
                                    @idProduto,
                                    @quantidade,
                                    @preco,
                                    @subtotal
                                )";

                            using (MySqlCommand comando = new MySqlCommand(
                                sqlItem, conexao, transacao))
                            {
                                comando.Parameters.AddWithValue("@idVenda", idVenda);
                                comando.Parameters.AddWithValue("@idProduto", item.IdProduto);
                                comando.Parameters.AddWithValue("@quantidade", item.Quantidade);
                                comando.Parameters.AddWithValue("@preco", preco);
                                comando.Parameters.AddWithValue("@subtotal", subtotalItem);
                                comando.ExecuteNonQuery();
                            }

                            string sqlEstoque = @"
                                UPDATE estoque
                                SET quantidade = @saldo,
                                    ultima_atualizacao = CURRENT_TIMESTAMP
                                WHERE id_produto = @idProduto";

                            using (MySqlCommand comando = new MySqlCommand(
                                sqlEstoque, conexao, transacao))
                            {
                                comando.Parameters.AddWithValue("@saldo", saldoPosterior);
                                comando.Parameters.AddWithValue("@idProduto", item.IdProduto);
                                comando.ExecuteNonQuery();
                            }

                            string sqlMovimentacao = @"
                                INSERT INTO movimentacoes_estoque
                                (
                                    id_produto,
                                    id_usuario,
                                    tipo,
                                    quantidade,
                                    saldo_anterior,
                                    saldo_posterior,
                                    motivo
                                )
                                VALUES
                                (
                                    @idProduto,
                                    @idUsuario,
                                    'SAIDA',
                                    @quantidade,
                                    @saldoAnterior,
                                    @saldoPosterior,
                                    @motivo
                                )";

                            using (MySqlCommand comando = new MySqlCommand(
                                sqlMovimentacao, conexao, transacao))
                            {
                                comando.Parameters.AddWithValue("@idProduto", item.IdProduto);
                                comando.Parameters.AddWithValue("@idUsuario", idUsuario);
                                comando.Parameters.AddWithValue("@quantidade", item.Quantidade);
                                comando.Parameters.AddWithValue("@saldoAnterior", saldoAnterior);
                                comando.Parameters.AddWithValue("@saldoPosterior", saldoPosterior);
                                comando.Parameters.AddWithValue(
                                    "@motivo", "Venda #" + idVenda);

                                comando.ExecuteNonQuery();
                            }
                        }

                        transacao.Commit();
                        return idVenda;
                    }
                    catch
                    {
                        transacao.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
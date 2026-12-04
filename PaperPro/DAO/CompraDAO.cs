using System;
using System.Collections.Generic;
using System.Data;
using MySqlConnector;
using PaperPro.Database;

namespace PaperPro.DAO
{
    public class ItemCompra
    {
        public int IdProduto { get; set; }
        public int Quantidade { get; set; }
    }

    public class CompraDAO
    {
        public DataTable ListarFornecedores()
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    SELECT id_fornecedor, nome_fantasia
                    FROM fornecedores
                    WHERE ativo = 1
                    ORDER BY nome_fantasia";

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
                conexao.Open();

                string sql = @"
                    SELECT
                        p.id_produto,
                        p.nome,
                        p.preco_custo,
                        COALESCE(e.quantidade, 0) AS estoque
                    FROM produtos p
                    LEFT JOIN estoque e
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

        public DataTable ListarPedidos()
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    SELECT
                        pc.id_pedido_compra,
                        f.nome_fantasia AS fornecedor,
                        u.nome AS usuario,
                        pc.data_pedido,
                        pc.data_recebimento,
                        pc.valor_total,
                        pc.status
                    FROM pedidos_compra pc
                    INNER JOIN fornecedores f
                        ON pc.id_fornecedor = f.id_fornecedor
                    INNER JOIN usuarios u
                        ON pc.id_usuario = u.id_usuario
                    ORDER BY pc.id_pedido_compra DESC";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(comando))
                {
                    DataTable tabela = new DataTable();
                    adapter.Fill(tabela);
                    return tabela;
                }
            }
        }

        public void RegistrarPedido(
            int idFornecedor,
            int idUsuario,
            List<ItemCompra> itens)
        {
            if (itens == null || itens.Count == 0)
                throw new Exception("Adicione pelo menos um produto ao pedido.");

            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                using (MySqlTransaction transacao = conexao.BeginTransaction())
                {
                    try
                    {
                        HashSet<int> produtosVerificados = new HashSet<int>();
                        decimal valorTotal = 0;

                        string sqlPedido = @"
                            INSERT INTO pedidos_compra
                            (id_fornecedor, id_usuario, data_pedido,
                             valor_total, status)
                            VALUES
                            (@fornecedor, @usuario, NOW(), 0, 'PENDENTE')";

                        int idPedido;

                        using (MySqlCommand comando = new MySqlCommand(
                            sqlPedido, conexao, transacao))
                        {
                            comando.Parameters.AddWithValue(
                                "@fornecedor", idFornecedor);
                            comando.Parameters.AddWithValue(
                                "@usuario", idUsuario);

                            comando.ExecuteNonQuery();
                            idPedido = (int)comando.LastInsertedId;
                        }

                        foreach (ItemCompra item in itens)
                        {
                            if (item.Quantidade <= 0)
                                throw new Exception("Quantidade inválida.");

                            if (!produtosVerificados.Add(item.IdProduto))
                                throw new Exception(
                                    "Não adicione o mesmo produto duas vezes.");

                            decimal precoCusto;

                            string sqlProduto = @"
                                SELECT preco_custo
                                FROM produtos
                                WHERE id_produto = @id
                                  AND ativo = 1
                                FOR UPDATE";

                            using (MySqlCommand comando = new MySqlCommand(
                                sqlProduto, conexao, transacao))
                            {
                                comando.Parameters.AddWithValue(
                                    "@id", item.IdProduto);

                                object resultado = comando.ExecuteScalar();

                                if (resultado == null)
                                    throw new Exception(
                                        "Produto não encontrado ou inativo.");

                                precoCusto = Convert.ToDecimal(resultado);
                            }

                            decimal subtotal = precoCusto * item.Quantidade;
                            valorTotal += subtotal;

                            string sqlItem = @"
                                INSERT INTO itens_pedido_compra
                                (id_pedido_compra, id_produto,
                                 quantidade, preco_unitario, subtotal)
                                VALUES
                                (@pedido, @produto, @quantidade,
                                 @preco, @subtotal)";

                            using (MySqlCommand comando = new MySqlCommand(
                                sqlItem, conexao, transacao))
                            {
                                comando.Parameters.AddWithValue(
                                    "@pedido", idPedido);
                                comando.Parameters.AddWithValue(
                                    "@produto", item.IdProduto);
                                comando.Parameters.AddWithValue(
                                    "@quantidade", item.Quantidade);
                                comando.Parameters.AddWithValue(
                                    "@preco", precoCusto);
                                comando.Parameters.AddWithValue(
                                    "@subtotal", subtotal);

                                comando.ExecuteNonQuery();
                            }
                        }

                        string sqlAtualizar = @"
                            UPDATE pedidos_compra
                            SET valor_total = @total
                            WHERE id_pedido_compra = @pedido";

                        using (MySqlCommand comando = new MySqlCommand(
                            sqlAtualizar, conexao, transacao))
                        {
                            comando.Parameters.AddWithValue(
                                "@total", valorTotal);
                            comando.Parameters.AddWithValue(
                                "@pedido", idPedido);

                            comando.ExecuteNonQuery();
                        }

                        transacao.Commit();
                    }
                    catch
                    {
                        transacao.Rollback();
                        throw;
                    }
                }
            }
        }

        public void ReceberPedido(int idPedido)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                using (MySqlTransaction transacao = conexao.BeginTransaction())
                {
                    try
                    {
                        string sqlStatus = @"
                            SELECT status
                            FROM pedidos_compra
                            WHERE id_pedido_compra = @pedido
                            FOR UPDATE";

                        string status;

                        using (MySqlCommand comando = new MySqlCommand(
                            sqlStatus, conexao, transacao))
                        {
                            comando.Parameters.AddWithValue(
                                "@pedido", idPedido);

                            object resultado = comando.ExecuteScalar();

                            if (resultado == null)
                                throw new Exception("Pedido não encontrado.");

                            status = resultado.ToString()!;
                        }

                        if (status != "PENDENTE")
                            throw new Exception(
                                "Somente pedidos pendentes podem ser recebidos.");

                        string sqlItens = @"
                            SELECT id_produto, quantidade
                            FROM itens_pedido_compra
                            WHERE id_pedido_compra = @pedido";

                        DataTable itens = new DataTable();

                        using (MySqlCommand comando = new MySqlCommand(
                            sqlItens, conexao, transacao))
                        {
                            comando.Parameters.AddWithValue(
                                "@pedido", idPedido);

                            using (MySqlDataAdapter adapter =
                                new MySqlDataAdapter(comando))
                            {
                                adapter.Fill(itens);
                            }
                        }

                        foreach (DataRow item in itens.Rows)
                        {
                            int idProduto = Convert.ToInt32(
                                item["id_produto"]);

                            int quantidade = Convert.ToInt32(
                                item["quantidade"]);

                            int saldoAnterior;

                            string sqlEstoque = @"
                                SELECT quantidade
                                FROM estoque
                                WHERE id_produto = @produto
                                FOR UPDATE";

                            using (MySqlCommand comando = new MySqlCommand(
                                sqlEstoque, conexao, transacao))
                            {
                                comando.Parameters.AddWithValue(
                                    "@produto", idProduto);

                                object resultado = comando.ExecuteScalar();

                                if (resultado == null)
                                    throw new Exception(
                                        "Estoque não encontrado para um produto.");

                                saldoAnterior = Convert.ToInt32(resultado);
                            }

                            int saldoPosterior = saldoAnterior + quantidade;

                            string sqlAtualizarEstoque = @"
                                UPDATE estoque
                                SET quantidade = @quantidade,
                                    ultima_atualizacao = NOW()
                                WHERE id_produto = @produto";

                            using (MySqlCommand comando = new MySqlCommand(
                                sqlAtualizarEstoque, conexao, transacao))
                            {
                                comando.Parameters.AddWithValue(
                                    "@quantidade", saldoPosterior);
                                comando.Parameters.AddWithValue(
                                    "@produto", idProduto);

                                comando.ExecuteNonQuery();
                            }

                            string sqlMovimentacao = @"
                                INSERT INTO movimentacoes_estoque
                                (id_produto, id_usuario, tipo, quantidade,
                                 saldo_anterior, saldo_posterior, motivo,
                                 data_movimentacao)
                                VALUES
                                (@produto, 1, 'ENTRADA', @quantidade,
                                 @anterior, @posterior, @motivo, NOW())";

                            using (MySqlCommand comando = new MySqlCommand(
                                sqlMovimentacao, conexao, transacao))
                            {
                                comando.Parameters.AddWithValue(
                                    "@produto", idProduto);
                                comando.Parameters.AddWithValue(
                                    "@quantidade", quantidade);
                                comando.Parameters.AddWithValue(
                                    "@anterior", saldoAnterior);
                                comando.Parameters.AddWithValue(
                                    "@posterior", saldoPosterior);
                                comando.Parameters.AddWithValue(
                                    "@motivo", "Recebimento do pedido #" + idPedido);

                                comando.ExecuteNonQuery();
                            }
                        }

                        string sqlFinalizar = @"
                            UPDATE pedidos_compra
                            SET status = 'RECEBIDO',
                                data_recebimento = NOW()
                            WHERE id_pedido_compra = @pedido";

                        using (MySqlCommand comando = new MySqlCommand(
                            sqlFinalizar, conexao, transacao))
                        {
                            comando.Parameters.AddWithValue(
                                "@pedido", idPedido);

                            comando.ExecuteNonQuery();
                        }

                        transacao.Commit();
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
using System;
using System.Data;
using MySqlConnector;
using PaperPro.Database;

namespace PaperPro.DAO
{
    public class EstoqueDAO
    {
        public DataTable Listar()
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                string sql = @"
                    SELECT
                        p.id_produto,
                        p.nome AS produto,
                        p.codigo_barras,
                        c.nome AS categoria,
                        e.quantidade,
                        p.estoque_minimo,
                        CASE
                            WHEN e.quantidade <= p.estoque_minimo
                            THEN 'ESTOQUE BAIXO'
                            ELSE 'NORMAL'
                        END AS situacao
                    FROM produtos p
                    INNER JOIN estoque e
                        ON p.id_produto = e.id_produto
                    INNER JOIN categorias c
                        ON p.id_categoria = c.id_categoria
                    WHERE p.ativo = 1
                    ORDER BY p.nome";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    using (MySqlDataAdapter adapter =
                           new MySqlDataAdapter(comando))
                    {
                        DataTable tabela = new DataTable();
                        adapter.Fill(tabela);
                        return tabela;
                    }
                }
            }
        }

        public void Movimentar(
            int idProduto,
            int idUsuario,
            string tipo,
            int quantidade,
            string motivo)
        {
            if (quantidade <= 0)
                throw new Exception("A quantidade deve ser maior que zero.");

            if (tipo != "ENTRADA" && tipo != "SAIDA")
                throw new Exception("Tipo de movimentação inválido.");

            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                using (MySqlTransaction transacao = conexao.BeginTransaction())
                {
                    try
                    {
                        int saldoAnterior;

                        string sqlConsulta = @"
                            SELECT quantidade
                            FROM estoque
                            WHERE id_produto = @idProduto
                            FOR UPDATE";

                        using (MySqlCommand comando = new MySqlCommand(
                            sqlConsulta, conexao, transacao))
                        {
                            comando.Parameters.AddWithValue(
                                "@idProduto", idProduto);

                            object? resultado = comando.ExecuteScalar();

                            if (resultado == null)
                                throw new Exception(
                                    "Estoque do produto não encontrado.");

                            saldoAnterior = Convert.ToInt32(resultado);
                        }

                        int saldoPosterior;

                        if (tipo == "ENTRADA")
                        {
                            saldoPosterior = saldoAnterior + quantidade;
                        }
                        else
                        {
                            if (quantidade > saldoAnterior)
                            {
                                throw new Exception(
                                    "Estoque insuficiente para realizar a saída.");
                            }

                            saldoPosterior = saldoAnterior - quantidade;
                        }

                        string sqlAtualizar = @"
                            UPDATE estoque
                            SET quantidade = @quantidade,
                                ultima_atualizacao = CURRENT_TIMESTAMP
                            WHERE id_produto = @idProduto";

                        using (MySqlCommand comando = new MySqlCommand(
                            sqlAtualizar, conexao, transacao))
                        {
                            comando.Parameters.AddWithValue(
                                "@quantidade", saldoPosterior);

                            comando.Parameters.AddWithValue(
                                "@idProduto", idProduto);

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
                                @tipo,
                                @quantidade,
                                @saldoAnterior,
                                @saldoPosterior,
                                @motivo
                            )";

                        using (MySqlCommand comando = new MySqlCommand(
                            sqlMovimentacao, conexao, transacao))
                        {
                            comando.Parameters.AddWithValue(
                                "@idProduto", idProduto);

                            comando.Parameters.AddWithValue(
                                "@idUsuario", idUsuario);

                            comando.Parameters.AddWithValue(
                                "@tipo", tipo);

                            comando.Parameters.AddWithValue(
                                "@quantidade", quantidade);

                            comando.Parameters.AddWithValue(
                                "@saldoAnterior", saldoAnterior);

                            comando.Parameters.AddWithValue(
                                "@saldoPosterior", saldoPosterior);

                            comando.Parameters.AddWithValue(
                                "@motivo", motivo);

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
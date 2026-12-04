using System;
using System.Data;
using MySqlConnector;
using PaperPro.Database;

namespace PaperPro.DAO
{
    public class ProdutoDAO
    {
        // LISTAR PRODUTOS
        public DataTable Listar()
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    SELECT
                        p.id_produto,
                        p.nome,
                        p.descricao,
                        p.codigo_barras,
                        c.nome AS categoria,
                        p.preco_custo,
                        p.preco_venda,
                        p.estoque_minimo,
                        COALESCE(e.quantidade, 0) AS estoque
                    FROM produtos p
                    INNER JOIN categorias c
                        ON p.id_categoria = c.id_categoria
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

        // LISTAR CATEGORIAS
        public DataTable ListarCategorias()
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    SELECT id_categoria, nome
                    FROM categorias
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

        // CADASTRAR PRODUTO
        public void Cadastrar(
            int idCategoria,
            string nome,
            string descricao,
            string codigoBarras,
            decimal precoCusto,
            decimal precoVenda,
            int estoqueMinimo)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                using (MySqlTransaction transacao = conexao.BeginTransaction())
                {
                    try
                    {
                        string sql = @"
                            INSERT INTO produtos
                            (id_categoria, nome, descricao, codigo_barras,
                             preco_custo, preco_venda, estoque_minimo, ativo)
                            VALUES
                            (@categoria, @nome, @descricao, @codigo,
                             @custo, @venda, @minimo, 1)";

                        int idProduto;

                        using (MySqlCommand comando = new MySqlCommand(sql, conexao, transacao))
                        {
                            comando.Parameters.AddWithValue("@categoria", idCategoria);
                            comando.Parameters.AddWithValue("@nome", nome);
                            comando.Parameters.AddWithValue("@descricao", descricao);
                            comando.Parameters.AddWithValue("@codigo", codigoBarras);
                            comando.Parameters.AddWithValue("@custo", precoCusto);
                            comando.Parameters.AddWithValue("@venda", precoVenda);
                            comando.Parameters.AddWithValue("@minimo", estoqueMinimo);

                            comando.ExecuteNonQuery();
                            idProduto = (int)comando.LastInsertedId;
                        }

                        string sqlEstoque = @"
                            INSERT INTO estoque (id_produto, quantidade)
                            VALUES (@id, 0)";

                        using (MySqlCommand comandoEstoque =
                               new MySqlCommand(sqlEstoque, conexao, transacao))
                        {
                            comandoEstoque.Parameters.AddWithValue("@id", idProduto);
                            comandoEstoque.ExecuteNonQuery();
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

        // ATUALIZAR PRODUTO
        public void Atualizar(
            int id,
            int idCategoria,
            string nome,
            string descricao,
            string codigoBarras,
            decimal precoCusto,
            decimal precoVenda,
            int estoqueMinimo)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    UPDATE produtos
                    SET id_categoria = @categoria,
                        nome = @nome,
                        descricao = @descricao,
                        codigo_barras = @codigo,
                        preco_custo = @custo,
                        preco_venda = @venda,
                        estoque_minimo = @minimo
                    WHERE id_produto = @id";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.Parameters.AddWithValue("@categoria", idCategoria);
                    comando.Parameters.AddWithValue("@nome", nome);
                    comando.Parameters.AddWithValue("@descricao", descricao);
                    comando.Parameters.AddWithValue("@codigo", codigoBarras);
                    comando.Parameters.AddWithValue("@custo", precoCusto);
                    comando.Parameters.AddWithValue("@venda", precoVenda);
                    comando.Parameters.AddWithValue("@minimo", estoqueMinimo);

                    comando.ExecuteNonQuery();
                }
            }
        }

        // EXCLUIR PRODUTO (EXCLUSÃO LÓGICA)
        public void Excluir(int id)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    UPDATE produtos
                    SET ativo = 0
                    WHERE id_produto = @id";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.ExecuteNonQuery();
                }
            }
        }

        // PESQUISAR PRODUTOS
        public DataTable Buscar(string pesquisa)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    SELECT
                        p.id_produto,
                        p.nome,
                        p.descricao,
                        p.codigo_barras,
                        c.nome AS categoria,
                        p.preco_custo,
                        p.preco_venda,
                        p.estoque_minimo,
                        COALESCE(e.quantidade, 0) AS estoque
                    FROM produtos p
                    INNER JOIN categorias c
                        ON p.id_categoria = c.id_categoria
                    LEFT JOIN estoque e
                        ON p.id_produto = e.id_produto
                    WHERE p.ativo = 1
                    AND (p.nome LIKE @pesquisa
                         OR p.codigo_barras LIKE @pesquisa)
                    ORDER BY p.nome";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue(
                        "@pesquisa", "%" + pesquisa + "%"
                    );

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(comando))
                    {
                        DataTable tabela = new DataTable();
                        adapter.Fill(tabela);
                        return tabela;
                    }
                }
            }
        }
    }
}
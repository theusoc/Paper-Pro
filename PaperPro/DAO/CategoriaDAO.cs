using System;
using System.Data;
using MySqlConnector;
using PaperPro.Database;

namespace PaperPro.DAO
{
    public class CategoriaDAO
    {
        public DataTable Listar()
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    SELECT id_categoria, nome, descricao
                    FROM categorias
                    WHERE ativo = 1
                    ORDER BY nome";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                using (MySqlDataAdapter adaptador = new MySqlDataAdapter(comando))
                {
                    DataTable tabela = new DataTable();
                    adaptador.Fill(tabela);
                    return tabela;
                }
            }
        }

        public void Cadastrar(string nome, string descricao)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    INSERT INTO categorias (nome, descricao)
                    VALUES (@nome, @descricao)";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@nome", nome);
                    comando.Parameters.AddWithValue("@descricao", descricao);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Atualizar(int id, string nome, string descricao)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    UPDATE categorias
                    SET nome = @nome, descricao = @descricao
                    WHERE id_categoria = @id";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.Parameters.AddWithValue("@nome", nome);
                    comando.Parameters.AddWithValue("@descricao", descricao);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Excluir(int id)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    UPDATE categorias
                    SET ativo = 0
                    WHERE id_categoria = @id";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public DataTable Buscar(string pesquisa)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    SELECT id_categoria, nome, descricao
                    FROM categorias
                    WHERE ativo = 1
                    AND nome LIKE @pesquisa
                    ORDER BY nome";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@pesquisa", "%" + pesquisa + "%");

                    using (MySqlDataAdapter adaptador = new MySqlDataAdapter(comando))
                    {
                        DataTable tabela = new DataTable();
                        adaptador.Fill(tabela);
                        return tabela;
                    }
                }
            }
        }
    }
}
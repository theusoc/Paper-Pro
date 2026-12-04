using System;
using System.Data;
using MySqlConnector;
using PaperPro.Database;

namespace PaperPro.DAO
{
    public class ClienteDAO
    {
        // LISTAR CLIENTES
        public DataTable Listar()
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    SELECT id_cliente, nome, cpf, telefone,
                           email, endereco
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

        // CADASTRAR CLIENTE
        public void Cadastrar(string nome, string cpf, string telefone,
                              string email, string endereco)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    INSERT INTO clientes
                    (nome, cpf, telefone, email, endereco, ativo)
                    VALUES
                    (@nome, @cpf, @telefone, @email, @endereco, 1)";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@nome", nome);
                    comando.Parameters.AddWithValue("@cpf", cpf);
                    comando.Parameters.AddWithValue("@telefone", telefone);
                    comando.Parameters.AddWithValue("@email", email);
                    comando.Parameters.AddWithValue("@endereco", endereco);

                    comando.ExecuteNonQuery();
                }
            }
        }

        // ATUALIZAR CLIENTE
        public void Atualizar(int id, string nome, string cpf,
                              string telefone, string email,
                              string endereco)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    UPDATE clientes
                    SET nome = @nome,
                        cpf = @cpf,
                        telefone = @telefone,
                        email = @email,
                        endereco = @endereco
                    WHERE id_cliente = @id";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.Parameters.AddWithValue("@nome", nome);
                    comando.Parameters.AddWithValue("@cpf", cpf);
                    comando.Parameters.AddWithValue("@telefone", telefone);
                    comando.Parameters.AddWithValue("@email", email);
                    comando.Parameters.AddWithValue("@endereco", endereco);

                    comando.ExecuteNonQuery();
                }
            }
        }

        // EXCLUIR CLIENTE
        public void Excluir(int id)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    UPDATE clientes
                    SET ativo = 0
                    WHERE id_cliente = @id";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.ExecuteNonQuery();
                }
            }
        }

        // PESQUISAR CLIENTE
        public DataTable Buscar(string pesquisa)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    SELECT id_cliente, nome, cpf, telefone,
                           email, endereco
                    FROM clientes
                    WHERE ativo = 1
                    AND (nome LIKE @pesquisa OR cpf LIKE @pesquisa)
                    ORDER BY nome";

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
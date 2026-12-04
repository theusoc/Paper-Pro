using System;
using System.Data;
using MySqlConnector;
using PaperPro.Database;

namespace PaperPro.DAO
{
    public class FornecedorDAO
    {
        public DataTable Listar()
        {
            using (var conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    SELECT
                        id_fornecedor,
                        razao_social,
                        nome_fantasia,
                        cnpj,
                        telefone,
                        email,
                        endereco
                    FROM fornecedores
                    WHERE ativo = 1
                    ORDER BY razao_social";

                using (var comando = new MySqlCommand(sql, conexao))
                using (var adapter = new MySqlDataAdapter(comando))
                {
                    DataTable tabela = new DataTable();
                    adapter.Fill(tabela);
                    return tabela;
                }
            }
        }

        public void Cadastrar(
            string razaoSocial,
            string nomeFantasia,
            string cnpj,
            string telefone,
            string email,
            string endereco)
        {
            using (var conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    INSERT INTO fornecedores
                    (razao_social, nome_fantasia, cnpj, telefone, email, endereco, ativo)
                    VALUES
                    (@razao, @fantasia, @cnpj, @telefone, @email, @endereco, 1)";

                using (var comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@razao", razaoSocial);
                    comando.Parameters.AddWithValue("@fantasia", nomeFantasia);
                    comando.Parameters.AddWithValue("@cnpj", cnpj);
                    comando.Parameters.AddWithValue("@telefone", telefone);
                    comando.Parameters.AddWithValue("@email", email);
                    comando.Parameters.AddWithValue("@endereco", endereco);

                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Atualizar(
            int id,
            string razaoSocial,
            string nomeFantasia,
            string cnpj,
            string telefone,
            string email,
            string endereco)
        {
            using (var conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    UPDATE fornecedores SET
                        razao_social = @razao,
                        nome_fantasia = @fantasia,
                        cnpj = @cnpj,
                        telefone = @telefone,
                        email = @email,
                        endereco = @endereco
                    WHERE id_fornecedor = @id";

                using (var comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.Parameters.AddWithValue("@razao", razaoSocial);
                    comando.Parameters.AddWithValue("@fantasia", nomeFantasia);
                    comando.Parameters.AddWithValue("@cnpj", cnpj);
                    comando.Parameters.AddWithValue("@telefone", telefone);
                    comando.Parameters.AddWithValue("@email", email);
                    comando.Parameters.AddWithValue("@endereco", endereco);

                    comando.ExecuteNonQuery();
                }
            }
        }

        public void Excluir(int id)
        {
            using (var conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    UPDATE fornecedores
                    SET ativo = 0
                    WHERE id_fornecedor = @id";

                using (var comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public DataTable Buscar(string pesquisa)
        {
            using (var conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    SELECT
                        id_fornecedor,
                        razao_social,
                        nome_fantasia,
                        cnpj,
                        telefone,
                        email,
                        endereco
                    FROM fornecedores
                    WHERE ativo = 1
                    AND (
                        razao_social LIKE @pesquisa
                        OR nome_fantasia LIKE @pesquisa
                        OR cnpj LIKE @pesquisa
                    )
                    ORDER BY razao_social";

                using (var comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue(
                        "@pesquisa", "%" + pesquisa + "%");

                    using (var adapter = new MySqlDataAdapter(comando))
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
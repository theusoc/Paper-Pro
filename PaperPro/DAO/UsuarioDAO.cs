using MySqlConnector;
using PaperPro.Database;

namespace PaperPro.DAO
{
    public class UsuarioDAO
    {
        public bool ValidarLogin(string email, string senha)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    SELECT COUNT(*)
                    FROM usuarios
                    WHERE email = @email
                    AND senha = @senha
                    AND tipo = 'ADMIN'
                    AND ativo = 1";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@email", email);
                    comando.Parameters.AddWithValue("@senha", senha);

                    int resultado = Convert.ToInt32(comando.ExecuteScalar());

                    return resultado > 0;
                }
            }
        }
    }
}
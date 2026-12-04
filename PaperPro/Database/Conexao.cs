using MySqlConnector;

namespace PaperPro.Database
{
    public static class Conexao
    {
        private static readonly string connectionString =
            "Server=localhost;" +
            "Port=3306;" +
            "Database=paperpro;" +
            "User ID=root;" +
            "Password=;" +
            "SslMode=None;";

        public static MySqlConnection ObterConexao()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
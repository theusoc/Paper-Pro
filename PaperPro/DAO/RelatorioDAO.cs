using MySqlConnector;
using System.Data;

namespace PaperPro.DAO
{
    public class RelatorioDAO
    {
        public DataTable ObterResumo()
        {
            using var conexao = Database.Conexao.ObterConexao();
            conexao.Open();

            string sql = @"
                SELECT
                    (SELECT COUNT(*) FROM vendas WHERE status = 'FINALIZADA') AS total_vendas,
                    (SELECT COALESCE(SUM(valor_total), 0) FROM vendas WHERE status = 'FINALIZADA') AS valor_vendido,
                    (SELECT COUNT(*) FROM vendas WHERE status = 'FINALIZADA' AND DATE(data_venda) = CURDATE()) AS vendas_hoje,
                    (SELECT COUNT(*)
                     FROM estoque e
                     JOIN produtos p ON p.id_produto = e.id_produto
                     WHERE e.quantidade <= p.estoque_minimo AND p.ativo = 1) AS estoque_baixo";

            using var comando = new MySqlCommand(sql, conexao);
            using var adaptador = new MySqlDataAdapter(comando);

            DataTable tabela = new DataTable();
            adaptador.Fill(tabela);

            return tabela;
        }

        public DataTable ListarVendas()
        {
            return Consultar(@"
                SELECT v.id_venda, COALESCE(c.nome, 'Cliente não informado') AS cliente,
                       u.nome AS usuario, v.data_venda, v.valor_total,
                       v.forma_pagamento, v.status
                FROM vendas v
                LEFT JOIN clientes c ON c.id_cliente = v.id_cliente
                INNER JOIN usuarios u ON u.id_usuario = v.id_usuario
                ORDER BY v.id_venda DESC");
        }

        public DataTable ListarProdutosMaisVendidos()
        {
            return Consultar(@"
                SELECT p.nome AS produto,
                       SUM(iv.quantidade) AS quantidade_vendida,
                       SUM(iv.subtotal) AS total_vendido
                FROM itens_venda iv
                INNER JOIN produtos p ON p.id_produto = iv.id_produto
                INNER JOIN vendas v ON v.id_venda = iv.id_venda
                WHERE v.status = 'FINALIZADA'
                GROUP BY p.id_produto, p.nome
                ORDER BY quantidade_vendida DESC");
        }

        public DataTable ListarEstoqueBaixo()
        {
            return Consultar(@"
                SELECT p.nome AS produto, e.quantidade,
                       p.estoque_minimo
                FROM estoque e
                INNER JOIN produtos p ON p.id_produto = e.id_produto
                WHERE e.quantidade <= p.estoque_minimo
                  AND p.ativo = 1
                ORDER BY e.quantidade ASC");
        }

        public DataTable ListarCompras()
        {
            return Consultar(@"
                SELECT pc.id_pedido_compra, f.nome_fantasia AS fornecedor,
                       u.nome AS usuario, pc.data_pedido,
                       pc.valor_total, pc.status
                FROM pedidos_compra pc
                INNER JOIN fornecedores f ON f.id_fornecedor = pc.id_fornecedor
                INNER JOIN usuarios u ON u.id_usuario = pc.id_usuario
                ORDER BY pc.id_pedido_compra DESC");
        }

        private DataTable Consultar(string sql)
        {
            using var conexao = Database.Conexao.ObterConexao();
            conexao.Open();

            using var comando = new MySqlCommand(sql, conexao);
            using var adaptador = new MySqlDataAdapter(comando);

            DataTable tabela = new DataTable();
            adaptador.Fill(tabela);

            return tabela;
        }
    }
}
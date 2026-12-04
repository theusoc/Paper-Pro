using System;
using System.Drawing;
using System.Windows.Forms;
using PaperPro.DAO;

namespace PaperPro.Forms
{
    public class RelatoriosForm : Form
    {
        private readonly RelatorioDAO relatorioDAO = new RelatorioDAO();

        private Label lblVendas = null!;
        private Label lblValor = null!;
        private Label lblHoje = null!;
        private Label lblEstoque = null!;

        private DataGridView tabelaVendas = null!;
        private DataGridView tabelaProdutos = null!;
        private DataGridView tabelaEstoque = null!;
        private DataGridView tabelaCompras = null!;

        public RelatoriosForm()
        {
            ConfigurarTela();
            CarregarRelatorios();
        }

        private void ConfigurarTela()
        {
            Text = "PaperPro - Relatórios";
            Size = new Size(1150, 850);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);

            Panel painelTopo = new Panel();
            painelTopo.Dock = DockStyle.Top;
            painelTopo.Height = 100;
            painelTopo.BackColor = Color.FromArgb(25, 45, 70);
            Controls.Add(painelTopo);

            Label titulo = new Label();
            titulo.Text = "Relatórios e Indicadores";
            titulo.Font = new Font("Arial", 22, FontStyle.Bold);
            titulo.ForeColor = Color.White;
            titulo.Location = new Point(25, 20);
            titulo.AutoSize = true;
            painelTopo.Controls.Add(titulo);

            Button btnAtualizar = new Button();
            btnAtualizar.Text = "Atualizar relatórios";
            btnAtualizar.Location = new Point(900, 30);
            btnAtualizar.Size = new Size(200, 40);
            btnAtualizar.BackColor = Color.FromArgb(38, 120, 180);
            btnAtualizar.ForeColor = Color.White;
            btnAtualizar.FlatStyle = FlatStyle.Flat;
            btnAtualizar.Click += (sender, e) => CarregarRelatorios();
            painelTopo.Controls.Add(btnAtualizar);

            Panel painelIndicadores = new Panel();
            painelIndicadores.Location = new Point(25, 120);
            painelIndicadores.Size = new Size(1080, 110);
            Controls.Add(painelIndicadores);

            lblVendas = CriarIndicador(
                painelIndicadores, "VENDAS REALIZADAS", 0);

            lblValor = CriarIndicador(
                painelIndicadores, "TOTAL VENDIDO", 270);

            lblHoje = CriarIndicador(
                painelIndicadores, "VENDAS HOJE", 540);

            lblEstoque = CriarIndicador(
                painelIndicadores, "PRODUTOS COM ESTOQUE BAIXO", 810);

            Label tituloVendas = CriarTitulo("Histórico de vendas", 250);
            Controls.Add(tituloVendas);

            tabelaVendas = CriarTabela(280, 140);
            Controls.Add(tabelaVendas);

            Label tituloProdutos = CriarTitulo(
                "Produtos mais vendidos", 435);
            Controls.Add(tituloProdutos);

            tabelaProdutos = CriarTabela(465, 125);
            Controls.Add(tabelaProdutos);

            Label tituloEstoque = CriarTitulo(
                "Produtos com estoque baixo", 620);
            Controls.Add(tituloEstoque);

            tabelaEstoque = CriarTabela(650, 100);
            Controls.Add(tabelaEstoque);

            Label tituloCompras = CriarTitulo(
                "Histórico de compras", 765);
            Controls.Add(tituloCompras);

            tabelaCompras = CriarTabela(795, 100);
            Controls.Add(tabelaCompras);
        }

        private Label CriarIndicador(
            Panel painel, string titulo, int esquerda)
        {
            Panel cartao = new Panel();
            cartao.Location = new Point(esquerda, 0);
            cartao.Size = new Size(255, 95);
            cartao.BackColor = Color.White;
            painel.Controls.Add(cartao);

            Label lblTitulo = new Label();
            lblTitulo.Text = titulo;
            lblTitulo.Font = new Font("Arial", 9, FontStyle.Bold);
            lblTitulo.ForeColor = Color.Gray;
            lblTitulo.Location = new Point(12, 12);
            lblTitulo.AutoSize = true;
            cartao.Controls.Add(lblTitulo);

            Label lblValor = new Label();
            lblValor.Text = "0";
            lblValor.Font = new Font("Arial", 20, FontStyle.Bold);
            lblValor.ForeColor = Color.FromArgb(35, 70, 110);
            lblValor.Location = new Point(12, 40);
            lblValor.AutoSize = true;
            cartao.Controls.Add(lblValor);

            return lblValor;
        }

        private Label CriarTitulo(string texto, int topo)
        {
            Label titulo = new Label();
            titulo.Text = texto;
            titulo.Font = new Font("Arial", 12, FontStyle.Bold);
            titulo.ForeColor = Color.FromArgb(35, 50, 70);
            titulo.Location = new Point(25, topo);
            titulo.AutoSize = true;

            return titulo;
        }

        private DataGridView CriarTabela(int topo, int altura)
        {
            DataGridView tabela = new DataGridView();

            tabela.Location = new Point(25, topo);
            tabela.Size = new Size(1080, altura);
            tabela.ReadOnly = true;
            tabela.AllowUserToAddRows = false;
            tabela.AllowUserToDeleteRows = false;
            tabela.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            tabela.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            tabela.MultiSelect = false;
            tabela.BackgroundColor = Color.White;
            tabela.RowHeadersVisible = false;

            return tabela;
        }

        private void CarregarRelatorios()
        {
            try
            {
                CarregarResumo();
                CarregarVendas();
                CarregarProdutos();
                CarregarEstoque();
                CarregarCompras();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao carregar relatórios:\n" + ex.Message,
                    "PaperPro"
                );
            }
        }

        private void CarregarResumo()
        {
            var tabela = relatorioDAO.ObterResumo();

            if (tabela.Rows.Count == 0)
                return;

            var linha = tabela.Rows[0];

            lblVendas.Text = linha["total_vendas"].ToString();

            lblValor.Text = Convert.ToDecimal(
                linha["valor_vendido"]).ToString("C2");

            lblHoje.Text = linha["vendas_hoje"].ToString();

            lblEstoque.Text = linha["estoque_baixo"].ToString();
        }

        private void CarregarVendas()
        {
            tabelaVendas.DataSource = relatorioDAO.ListarVendas();

            if (tabelaVendas.Columns["id_venda"] != null)
                tabelaVendas.Columns["id_venda"].HeaderText = "Nº Venda";

            if (tabelaVendas.Columns["data_venda"] != null)
                tabelaVendas.Columns["data_venda"].HeaderText = "Data";

            if (tabelaVendas.Columns["cliente"] != null)
                tabelaVendas.Columns["cliente"].HeaderText = "Cliente";

            if (tabelaVendas.Columns["responsavel"] != null)
                tabelaVendas.Columns["responsavel"].HeaderText = "Responsável";

            if (tabelaVendas.Columns["valor_total"] != null)
            {
                tabelaVendas.Columns["valor_total"].HeaderText = "Valor";
                tabelaVendas.Columns["valor_total"].DefaultCellStyle.Format = "C2";
            }

            if (tabelaVendas.Columns["forma_pagamento"] != null)
                tabelaVendas.Columns["forma_pagamento"].HeaderText = "Pagamento";

            if (tabelaVendas.Columns["status"] != null)
                tabelaVendas.Columns["status"].HeaderText = "Situação";
        }

        private void CarregarProdutos()
        {
            tabelaProdutos.DataSource =
                relatorioDAO.ListarProdutosMaisVendidos();

            if (tabelaProdutos.Columns["produto"] != null)
                tabelaProdutos.Columns["produto"].HeaderText = "Produto";

            if (tabelaProdutos.Columns["quantidade_vendida"] != null)
                tabelaProdutos.Columns["quantidade_vendida"].HeaderText =
                    "Quantidade vendida";

            if (tabelaProdutos.Columns["valor_total"] != null)
            {
                tabelaProdutos.Columns["valor_total"].HeaderText =
                    "Valor total";

                tabelaProdutos.Columns["valor_total"].DefaultCellStyle.Format =
                    "C2";
            }
        }

        private void CarregarEstoque()
        {
            tabelaEstoque.DataSource =
                relatorioDAO.ListarEstoqueBaixo();

            if (tabelaEstoque.Columns["id_produto"] != null)
                tabelaEstoque.Columns["id_produto"].HeaderText = "Código";

            if (tabelaEstoque.Columns["produto"] != null)
                tabelaEstoque.Columns["produto"].HeaderText = "Produto";

            if (tabelaEstoque.Columns["categoria"] != null)
                tabelaEstoque.Columns["categoria"].HeaderText = "Categoria";

            if (tabelaEstoque.Columns["estoque_atual"] != null)
                tabelaEstoque.Columns["estoque_atual"].HeaderText =
                    "Estoque atual";

            if (tabelaEstoque.Columns["estoque_minimo"] != null)
                tabelaEstoque.Columns["estoque_minimo"].HeaderText =
                    "Estoque mínimo";
        }

        private void CarregarCompras()
        {
            tabelaCompras.DataSource = relatorioDAO.ListarCompras();

            if (tabelaCompras.Columns["id_pedido_compra"] != null)
                tabelaCompras.Columns["id_pedido_compra"].HeaderText =
                    "Nº Pedido";

            if (tabelaCompras.Columns["fornecedor"] != null)
                tabelaCompras.Columns["fornecedor"].HeaderText =
                    "Fornecedor";

            if (tabelaCompras.Columns["responsavel"] != null)
                tabelaCompras.Columns["responsavel"].HeaderText =
                    "Responsável";

            if (tabelaCompras.Columns["data_pedido"] != null)
                tabelaCompras.Columns["data_pedido"].HeaderText =
                    "Data do pedido";

            if (tabelaCompras.Columns["data_recebimento"] != null)
                tabelaCompras.Columns["data_recebimento"].HeaderText =
                    "Recebimento";

            if (tabelaCompras.Columns["valor_total"] != null)
            {
                tabelaCompras.Columns["valor_total"].HeaderText =
                    "Valor total";

                tabelaCompras.Columns["valor_total"].DefaultCellStyle.Format =
                    "C2";
            }

            if (tabelaCompras.Columns["status"] != null)
                tabelaCompras.Columns["status"].HeaderText = "Situação";
        }
    }
}
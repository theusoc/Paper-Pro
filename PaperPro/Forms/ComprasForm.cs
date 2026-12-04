using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using PaperPro.DAO;

namespace PaperPro.Forms
{
    public class ComprasForm : Form
    {
        private readonly CompraDAO compraDAO = new CompraDAO();
        private readonly List<ItemCompra> carrinho = new List<ItemCompra>();

        private ComboBox cmbFornecedor = null!;
        private ComboBox cmbProduto = null!;
        private TextBox txtQuantidade = null!;
        private DataGridView tabelaCarrinho = null!;
        private DataGridView tabelaPedidos = null!;
        private Label lblTotal = null!;

        private decimal valorTotal = 0;

        private const int ID_USUARIO = 1;

        public ComprasForm()
        {
            ConfigurarTela();
            CarregarFornecedores();
            CarregarProdutos();
            CarregarPedidos();
            AtualizarCarrinho();
        }

        private void ConfigurarTela()
        {
            Text = "PaperPro - Compras";
            Size = new Size(1000, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);

            Label titulo = new Label();
            titulo.Text = "Gerenciamento de Compras";
            titulo.Font = new Font("Arial", 20, FontStyle.Bold);
            titulo.Location = new Point(25, 20);
            titulo.AutoSize = true;
            Controls.Add(titulo);

            Label lblFornecedor = new Label();
            lblFornecedor.Text = "Fornecedor:";
            lblFornecedor.Location = new Point(25, 80);
            lblFornecedor.AutoSize = true;
            Controls.Add(lblFornecedor);

            cmbFornecedor = new ComboBox();
            cmbFornecedor.Location = new Point(25, 105);
            cmbFornecedor.Width = 300;
            cmbFornecedor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFornecedor.DisplayMember = "nome_fantasia";
            cmbFornecedor.ValueMember = "id_fornecedor";
            Controls.Add(cmbFornecedor);

            Label lblProduto = new Label();
            lblProduto.Text = "Produto:";
            lblProduto.Location = new Point(350, 80);
            lblProduto.AutoSize = true;
            Controls.Add(lblProduto);

            cmbProduto = new ComboBox();
            cmbProduto.Location = new Point(350, 105);
            cmbProduto.Width = 300;
            cmbProduto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProduto.DisplayMember = "nome";
            cmbProduto.ValueMember = "id_produto";
            Controls.Add(cmbProduto);

            Label lblQuantidade = new Label();
            lblQuantidade.Text = "Quantidade:";
            lblQuantidade.Location = new Point(675, 80);
            lblQuantidade.AutoSize = true;
            Controls.Add(lblQuantidade);

            txtQuantidade = new TextBox();
            txtQuantidade.Location = new Point(675, 105);
            txtQuantidade.Width = 100;
            txtQuantidade.Text = "1";
            Controls.Add(txtQuantidade);

            Button btnAdicionar = new Button();
            btnAdicionar.Text = "Adicionar produto";
            btnAdicionar.Location = new Point(790, 103);
            btnAdicionar.Size = new Size(160, 32);
            btnAdicionar.BackColor = Color.FromArgb(38, 100, 150);
            btnAdicionar.ForeColor = Color.White;
            btnAdicionar.FlatStyle = FlatStyle.Flat;
            btnAdicionar.Click += (sender, e) => AdicionarProduto();
            Controls.Add(btnAdicionar);

            Label lblCarrinho = new Label();
            lblCarrinho.Text = "Produtos do pedido";
            lblCarrinho.Font = new Font("Arial", 12, FontStyle.Bold);
            lblCarrinho.Location = new Point(25, 160);
            lblCarrinho.AutoSize = true;
            Controls.Add(lblCarrinho);

            tabelaCarrinho = new DataGridView();
            tabelaCarrinho.Location = new Point(25, 190);
            tabelaCarrinho.Size = new Size(925, 170);
            ConfigurarTabela(tabelaCarrinho);
            Controls.Add(tabelaCarrinho);

            lblTotal = new Label();
            lblTotal.Text = "Total: R$ 0,00";
            lblTotal.Font = new Font("Arial", 14, FontStyle.Bold);
            lblTotal.Location = new Point(25, 375);
            lblTotal.AutoSize = true;
            Controls.Add(lblTotal);

            Button btnRemover = new Button();
            btnRemover.Text = "Remover produto";
            btnRemover.Location = new Point(25, 410);
            btnRemover.Size = new Size(150, 35);
            btnRemover.Click += (sender, e) => RemoverProduto();
            Controls.Add(btnRemover);

            Button btnRegistrar = new Button();
            btnRegistrar.Text = "Registrar pedido";
            btnRegistrar.Location = new Point(790, 410);
            btnRegistrar.Size = new Size(160, 35);
            btnRegistrar.BackColor = Color.FromArgb(35, 130, 80);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.Click += (sender, e) => RegistrarPedido();
            Controls.Add(btnRegistrar);

            Label lblPedidos = new Label();
            lblPedidos.Text = "Histórico de pedidos";
            lblPedidos.Font = new Font("Arial", 12, FontStyle.Bold);
            lblPedidos.Location = new Point(25, 465);
            lblPedidos.AutoSize = true;
            Controls.Add(lblPedidos);

            tabelaPedidos = new DataGridView();
            tabelaPedidos.Location = new Point(25, 495);
            tabelaPedidos.Size = new Size(925, 125);
            ConfigurarTabela(tabelaPedidos);
            Controls.Add(tabelaPedidos);

            Button btnReceber = new Button();
            btnReceber.Text = "Receber pedido selecionado";
            btnReceber.Location = new Point(700, 630);
            btnReceber.Size = new Size(250, 35);
            btnReceber.BackColor = Color.FromArgb(35, 130, 80);
            btnReceber.ForeColor = Color.White;
            btnReceber.FlatStyle = FlatStyle.Flat;
            btnReceber.Click += (sender, e) => ReceberPedido();
            Controls.Add(btnReceber);
        }

        private void ConfigurarTabela(DataGridView tabela)
        {
            tabela.ReadOnly = true;
            tabela.AllowUserToAddRows = false;
            tabela.AllowUserToDeleteRows = false;
            tabela.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabela.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabela.MultiSelect = false;
            tabela.BackgroundColor = Color.White;
            tabela.RowHeadersVisible = false;
        }

        private void CarregarFornecedores()
        {
            cmbFornecedor.DataSource = compraDAO.ListarFornecedores();
        }

        private void CarregarProdutos()
        {
            cmbProduto.DataSource = compraDAO.ListarProdutos();
        }

        private void CarregarPedidos()
        {
            tabelaPedidos.DataSource = compraDAO.ListarPedidos();

            if (tabelaPedidos.Columns["id_pedido_compra"] != null)
                tabelaPedidos.Columns["id_pedido_compra"].HeaderText = "Nº Pedido";

            if (tabelaPedidos.Columns["fornecedor"] != null)
                tabelaPedidos.Columns["fornecedor"].HeaderText = "Fornecedor";

            if (tabelaPedidos.Columns["usuario"] != null)
                tabelaPedidos.Columns["usuario"].HeaderText = "Responsável";

            if (tabelaPedidos.Columns["data_pedido"] != null)
                tabelaPedidos.Columns["data_pedido"].HeaderText = "Data do pedido";

            if (tabelaPedidos.Columns["data_recebimento"] != null)
                tabelaPedidos.Columns["data_recebimento"].HeaderText = "Recebimento";

            if (tabelaPedidos.Columns["valor_total"] != null)
            {
                tabelaPedidos.Columns["valor_total"].HeaderText = "Valor total";
                tabelaPedidos.Columns["valor_total"].DefaultCellStyle.Format = "C2";
            }

            if (tabelaPedidos.Columns["status"] != null)
                tabelaPedidos.Columns["status"].HeaderText = "Situação";
        }

        private void AdicionarProduto()
        {
            if (cmbProduto.SelectedValue == null)
            {
                MessageBox.Show("Selecione um produto.");
                return;
            }

            if (!int.TryParse(txtQuantidade.Text, out int quantidade) ||
                quantidade <= 0)
            {
                MessageBox.Show("Informe uma quantidade válida.");
                return;
            }

            int idProduto = Convert.ToInt32(cmbProduto.SelectedValue);

            foreach (ItemCompra item in carrinho)
            {
                if (item.IdProduto == idProduto)
                {
                    MessageBox.Show("Esse produto já está no pedido.");
                    return;
                }
            }

            carrinho.Add(new ItemCompra
            {
                IdProduto = idProduto,
                Quantidade = quantidade
            });

            AtualizarCarrinho();
            txtQuantidade.Text = "1";
        }

        private void AtualizarCarrinho()
        {
            DataTable tabela = new DataTable();

            tabela.Columns.Add("Produto");
            tabela.Columns.Add("Quantidade", typeof(int));
            tabela.Columns.Add("Preço de custo", typeof(decimal));
            tabela.Columns.Add("Subtotal", typeof(decimal));
            tabela.Columns.Add("IdProduto", typeof(int));

            valorTotal = 0;

            DataTable produtos = compraDAO.ListarProdutos();

            foreach (ItemCompra item in carrinho)
            {
                DataRow[] encontrados = produtos.Select(
                    "id_produto = " + item.IdProduto);

                if (encontrados.Length == 0)
                    continue;

                DataRow produto = encontrados[0];

                string nome = produto["nome"].ToString()!;
                decimal preco = Convert.ToDecimal(produto["preco_custo"]);
                decimal subtotal = preco * item.Quantidade;

                valorTotal += subtotal;

                tabela.Rows.Add(
                    nome,
                    item.Quantidade,
                    preco,
                    subtotal,
                    item.IdProduto
                );
            }

            tabelaCarrinho.DataSource = tabela;

            tabelaCarrinho.Columns["IdProduto"].Visible = false;
            tabelaCarrinho.Columns["Preço de custo"].DefaultCellStyle.Format = "C2";
            tabelaCarrinho.Columns["Subtotal"].DefaultCellStyle.Format = "C2";

            lblTotal.Text = "Total: " + valorTotal.ToString("C2");
        }

        private void RemoverProduto()
        {
            if (tabelaCarrinho.CurrentRow == null)
            {
                MessageBox.Show("Selecione um produto para remover.");
                return;
            }

            int idProduto = Convert.ToInt32(
                tabelaCarrinho.CurrentRow.Cells["IdProduto"].Value);

            carrinho.RemoveAll(x => x.IdProduto == idProduto);

            AtualizarCarrinho();
        }

        private void RegistrarPedido()
        {
            if (cmbFornecedor.SelectedValue == null)
            {
                MessageBox.Show("Selecione um fornecedor.");
                return;
            }

            if (carrinho.Count == 0)
            {
                MessageBox.Show("Adicione produtos ao pedido.");
                return;
            }

            DialogResult confirmacao = MessageBox.Show(
                "Deseja registrar este pedido de compra?",
                "Confirmar pedido",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacao != DialogResult.Yes)
                return;

            try
            {
                int idFornecedor = Convert.ToInt32(
                    cmbFornecedor.SelectedValue);

                compraDAO.RegistrarPedido(
                    idFornecedor,
                    ID_USUARIO,
                    carrinho
                );

                MessageBox.Show(
                    "Pedido registrado com sucesso!\n\n" +
                    "Total: " + valorTotal.ToString("C2"),
                    "PaperPro"
                );

                carrinho.Clear();
                AtualizarCarrinho();
                CarregarPedidos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao registrar pedido:\n" + ex.Message,
                    "PaperPro"
                );
            }
        }

        private void ReceberPedido()
        {
            if (tabelaPedidos.CurrentRow == null)
            {
                MessageBox.Show("Selecione um pedido.");
                return;
            }

            int idPedido = Convert.ToInt32(
                tabelaPedidos.CurrentRow.Cells["id_pedido_compra"].Value);

            DialogResult confirmacao = MessageBox.Show(
                "Deseja confirmar o recebimento deste pedido?\n\n" +
                "Os produtos serão adicionados ao estoque.",
                "Receber pedido",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacao != DialogResult.Yes)
                return;

            try
            {
                compraDAO.ReceberPedido(idPedido);

                MessageBox.Show(
                    "Pedido recebido!\nEstoque atualizado com sucesso.",
                    "PaperPro"
                );

                CarregarPedidos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao receber pedido:\n" + ex.Message,
                    "PaperPro"
                );
            }
        }
    }
}
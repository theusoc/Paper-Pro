using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using PaperPro.DAO;

namespace PaperPro.Forms
{
    public class VendasForm : Form
    {
        private readonly VendaDAO vendaDAO = new VendaDAO();

        private ComboBox cbCliente = null!;
        private ComboBox cbProduto = null!;
        private ComboBox cbPagamento = null!;
        private TextBox txtQuantidade = null!;
        private TextBox txtDesconto = null!;
        private DataGridView tabela = null!;
        private Label lblTotal = null!;

        private DataTable produtos = new DataTable();

        private readonly List<ItemVenda> carrinho = new List<ItemVenda>();

        private const int ID_USUARIO = 1;

        public VendasForm()
        {
            ConfigurarTela();
            CarregarClientes();
            CarregarProdutos();
            AtualizarCarrinho();
        }

        private void ConfigurarTela()
        {
            Text = "PaperPro - Vendas";
            Size = new Size(1000, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);

            Label titulo = new Label();
            titulo.Text = "Realizar Venda";
            titulo.Font = new Font("Arial", 22, FontStyle.Bold);
            titulo.ForeColor = Color.FromArgb(35, 50, 70);
            titulo.Location = new Point(25, 20);
            titulo.AutoSize = true;

            Label cliente = new Label();
            cliente.Text = "Cliente:";
            cliente.Location = new Point(30, 85);
            cliente.AutoSize = true;

            cbCliente = new ComboBox();
            cbCliente.Location = new Point(30, 110);
            cbCliente.Width = 250;
            cbCliente.DropDownStyle = ComboBoxStyle.DropDownList;

            Label produto = new Label();
            produto.Text = "Produto:";
            produto.Location = new Point(30, 160);
            produto.AutoSize = true;

            cbProduto = new ComboBox();
            cbProduto.Location = new Point(30, 185);
            cbProduto.Width = 300;
            cbProduto.DropDownStyle = ComboBoxStyle.DropDownList;

            Label quantidade = new Label();
            quantidade.Text = "Quantidade:";
            quantidade.Location = new Point(350, 160);
            quantidade.AutoSize = true;

            txtQuantidade = new TextBox();
            txtQuantidade.Location = new Point(350, 185);
            txtQuantidade.Width = 100;

            Button adicionar = new Button();
            adicionar.Text = "Adicionar Produto";
            adicionar.Location = new Point(475, 182);
            adicionar.Size = new Size(150, 32);
            adicionar.BackColor = Color.FromArgb(40, 110, 170);
            adicionar.ForeColor = Color.White;
            adicionar.FlatStyle = FlatStyle.Flat;
            adicionar.Click += (sender, e) => AdicionarProduto();

            tabela = new DataGridView();
            tabela.Location = new Point(30, 240);
            tabela.Size = new Size(920, 260);
            tabela.ReadOnly = true;
            tabela.AllowUserToAddRows = false;
            tabela.AllowUserToDeleteRows = false;
            tabela.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabela.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabela.MultiSelect = false;
            tabela.BackgroundColor = Color.White;

            Label desconto = new Label();
            desconto.Text = "Desconto (R$):";
            desconto.Location = new Point(30, 525);
            desconto.AutoSize = true;

            txtDesconto = new TextBox();
            txtDesconto.Location = new Point(30, 550);
            txtDesconto.Width = 120;
            txtDesconto.Text = "0";

            txtDesconto.TextChanged += (sender, e) => AtualizarCarrinho();

            Label pagamento = new Label();
            pagamento.Text = "Forma de pagamento:";
            pagamento.Location = new Point(190, 525);
            pagamento.AutoSize = true;

            cbPagamento = new ComboBox();
            cbPagamento.Location = new Point(190, 550);
            cbPagamento.Width = 200;
            cbPagamento.DropDownStyle = ComboBoxStyle.DropDownList;

            cbPagamento.Items.Add("DINHEIRO");
            cbPagamento.Items.Add("PIX");
            cbPagamento.Items.Add("CARTAO_CREDITO");
            cbPagamento.Items.Add("CARTAO_DEBITO");
            cbPagamento.Items.Add("OUTRO");
            cbPagamento.SelectedIndex = 0;

            lblTotal = new Label();
            lblTotal.Text = "Total: R$ 0,00";
            lblTotal.Font = new Font("Arial", 18, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(35, 130, 75);
            lblTotal.Location = new Point(600, 540);
            lblTotal.AutoSize = true;

            Button remover = new Button();
            remover.Text = "Remover item";
            remover.Location = new Point(30, 610);
            remover.Size = new Size(130, 35);
            remover.Click += (sender, e) => RemoverProduto();

            Button finalizar = new Button();
            finalizar.Text = "Finalizar Venda";
            finalizar.Location = new Point(760, 600);
            finalizar.Size = new Size(190, 45);
            finalizar.BackColor = Color.FromArgb(40, 140, 85);
            finalizar.ForeColor = Color.White;
            finalizar.Font = new Font("Arial", 10, FontStyle.Bold);
            finalizar.FlatStyle = FlatStyle.Flat;
            finalizar.Click += (sender, e) => FinalizarVenda();

            Controls.Add(titulo);
            Controls.Add(cliente);
            Controls.Add(cbCliente);
            Controls.Add(produto);
            Controls.Add(cbProduto);
            Controls.Add(quantidade);
            Controls.Add(txtQuantidade);
            Controls.Add(adicionar);
            Controls.Add(tabela);
            Controls.Add(desconto);
            Controls.Add(txtDesconto);
            Controls.Add(pagamento);
            Controls.Add(cbPagamento);
            Controls.Add(lblTotal);
            Controls.Add(remover);
            Controls.Add(finalizar);
        }

        private void CarregarClientes()
        {
            try
            {
                DataTable clientes = vendaDAO.ListarClientes();

                cbCliente.DataSource = clientes;
                cbCliente.DisplayMember = "nome";
                cbCliente.ValueMember = "id_cliente";
                cbCliente.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar clientes: " + ex.Message);
            }
        }

        private void CarregarProdutos()
        {
            try
            {
                produtos = vendaDAO.ListarProdutos();

                cbProduto.DataSource = produtos;
                cbProduto.DisplayMember = "nome";
                cbProduto.ValueMember = "id_produto";
                cbProduto.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar produtos: " + ex.Message);
            }
        }

        private void AdicionarProduto()
        {
            if (cbProduto.SelectedValue == null)
            {
                MessageBox.Show("Selecione um produto.");
                return;
            }

            if (!int.TryParse(txtQuantidade.Text, out int quantidade)
                || quantidade <= 0)
            {
                MessageBox.Show("Informe uma quantidade válida.");
                return;
            }

            int idProduto = Convert.ToInt32(cbProduto.SelectedValue);

            DataRow[] encontrados = produtos.Select(
                "id_produto = " + idProduto);

            if (encontrados.Length == 0)
            {
                MessageBox.Show("Produto não encontrado.");
                return;
            }

            int estoque = Convert.ToInt32(encontrados[0]["estoque"]);

            ItemVenda? existente = carrinho.Find(
                item => item.IdProduto == idProduto);

            int quantidadeAtual = existente?.Quantidade ?? 0;

            if (quantidade + quantidadeAtual > estoque)
            {
                MessageBox.Show(
                    "Quantidade maior que o estoque disponível.\n" +
                    "Estoque atual: " + estoque);
                return;
            }

            if (existente != null)
            {
                existente.Quantidade += quantidade;
            }
            else
            {
                carrinho.Add(new ItemVenda
                {
                    IdProduto = idProduto,
                    Quantidade = quantidade
                });
            }

            txtQuantidade.Clear();
            cbProduto.SelectedIndex = -1;

            AtualizarCarrinho();
        }

        private void AtualizarCarrinho()
        {
            DataTable tabelaCarrinho = new DataTable();

            tabelaCarrinho.Columns.Add("Produto");
            tabelaCarrinho.Columns.Add("Quantidade", typeof(int));
            tabelaCarrinho.Columns.Add("Preço unitário", typeof(decimal));
            tabelaCarrinho.Columns.Add("Subtotal", typeof(decimal));
            tabelaCarrinho.Columns.Add("id_produto", typeof(int));

            decimal subtotalVenda = 0;

            foreach (ItemVenda item in carrinho)
            {
                DataRow[] encontrados = produtos.Select(
                    "id_produto = " + item.IdProduto);

                if (encontrados.Length == 0)
                    continue;

                string nome = encontrados[0]["nome"].ToString() ?? "";
                decimal preco = Convert.ToDecimal(
                    encontrados[0]["preco_venda"]);

                decimal subtotal = preco * item.Quantidade;
                subtotalVenda += subtotal;

                tabelaCarrinho.Rows.Add(
                    nome,
                    item.Quantidade,
                    preco,
                    subtotal,
                    item.IdProduto);
            }

            tabela.DataSource = tabelaCarrinho;

            if (tabela.Columns.Contains("id_produto"))
                tabela.Columns["id_produto"]!.Visible = false;

            decimal desconto = 0;

            if (!decimal.TryParse(
                txtDesconto.Text,
                out desconto))
            {
                desconto = 0;
            }

            if (desconto < 0)
                desconto = 0;

            decimal total = Math.Max(0, subtotalVenda - desconto);

            lblTotal.Text = "Total: " + total.ToString("C2");
        }

        private void RemoverProduto()
        {
            if (tabela.CurrentRow == null)
            {
                MessageBox.Show("Selecione um produto para remover.");
                return;
            }

            if (tabela.CurrentRow.Cells["id_produto"].Value == null)
                return;

            int idProduto = Convert.ToInt32(
                tabela.CurrentRow.Cells["id_produto"].Value);

            ItemVenda? item = carrinho.Find(
                x => x.IdProduto == idProduto);

            if (item != null)
                carrinho.Remove(item);

            AtualizarCarrinho();
        }

        private void FinalizarVenda()
        {
            if (carrinho.Count == 0)
            {
                MessageBox.Show("Adicione produtos ao carrinho.");
                return;
            }

            decimal desconto;

            if (!decimal.TryParse(txtDesconto.Text, out desconto)
                || desconto < 0)
            {
                MessageBox.Show("Informe um desconto válido.");
                return;
            }

            if (cbPagamento.SelectedItem == null)
            {
                MessageBox.Show("Selecione uma forma de pagamento.");
                return;
            }

            int? idCliente = null;

            if (cbCliente.SelectedValue != null)
            {
                idCliente = Convert.ToInt32(cbCliente.SelectedValue);
            }

            string pagamento = cbPagamento.SelectedItem.ToString()!;

            DialogResult confirmacao = MessageBox.Show(
                "Deseja realmente finalizar esta venda?",
                "Confirmar venda",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacao != DialogResult.Yes)
                return;

            try
            {
                int idVenda = vendaDAO.FinalizarVenda(
                    idCliente,
                    ID_USUARIO,
                    pagamento,
                    desconto,
                    carrinho);

                MessageBox.Show(
                    "Venda realizada com sucesso!\nNúmero da venda: " + idVenda,
                    "PaperPro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                carrinho.Clear();
                txtDesconto.Text = "0";

                CarregarProdutos();
                AtualizarCarrinho();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao finalizar venda:\n" + ex.Message,
                    "PaperPro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
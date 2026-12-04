using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using PaperPro.DAO;

namespace PaperPro.Forms
{
    public class EstoqueForm : Form
    {
        private readonly EstoqueDAO estoqueDAO = new EstoqueDAO();

        private DataGridView tabela = null!;
        private ComboBox cbProduto = null!;
        private TextBox txtQuantidade = null!;
        private TextBox txtMotivo = null!;

        private const int ID_USUARIO = 1;

        public EstoqueForm()
        {
            ConfigurarTela();
            CarregarEstoque();
            CarregarProdutos();
        }

        private void ConfigurarTela()
        {
            Text = "PaperPro - Controle de Estoque";
            Size = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);

            Label titulo = new Label();
            titulo.Text = "Controle de Estoque";
            titulo.Font = new Font("Arial", 22, FontStyle.Bold);
            titulo.ForeColor = Color.FromArgb(35, 50, 70);
            titulo.Location = new Point(25, 20);
            titulo.AutoSize = true;

            Label produto = new Label();
            produto.Text = "Produto:";
            produto.Location = new Point(30, 85);
            produto.AutoSize = true;

            cbProduto = new ComboBox();
            cbProduto.Location = new Point(30, 110);
            cbProduto.Width = 250;
            cbProduto.DropDownStyle = ComboBoxStyle.DropDownList;

            Label quantidade = new Label();
            quantidade.Text = "Quantidade:";
            quantidade.Location = new Point(300, 85);
            quantidade.AutoSize = true;

            txtQuantidade = new TextBox();
            txtQuantidade.Location = new Point(300, 110);
            txtQuantidade.Width = 120;

            Label motivo = new Label();
            motivo.Text = "Motivo:";
            motivo.Location = new Point(440, 85);
            motivo.AutoSize = true;

            txtMotivo = new TextBox();
            txtMotivo.Location = new Point(440, 110);
            txtMotivo.Width = 250;

            Button entrada = new Button();
            entrada.Text = "Registrar Entrada";
            entrada.Location = new Point(710, 105);
            entrada.Size = new Size(120, 35);
            entrada.BackColor = Color.FromArgb(40, 140, 85);
            entrada.ForeColor = Color.White;
            entrada.FlatStyle = FlatStyle.Flat;
            entrada.Click += (sender, e) => RegistrarMovimentacao("ENTRADA");

            Button saida = new Button();
            saida.Text = "Registrar Saída";
            saida.Location = new Point(840, 105);
            saida.Size = new Size(120, 35);
            saida.BackColor = Color.FromArgb(180, 65, 65);
            saida.ForeColor = Color.White;
            saida.FlatStyle = FlatStyle.Flat;
            saida.Click += (sender, e) => RegistrarMovimentacao("SAIDA");

            tabela = new DataGridView();
            tabela.Location = new Point(30, 175);
            tabela.Size = new Size(930, 400);
            tabela.ReadOnly = true;
            tabela.AllowUserToAddRows = false;
            tabela.AllowUserToDeleteRows = false;
            tabela.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabela.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabela.MultiSelect = false;
            tabela.BackgroundColor = Color.White;

            Controls.Add(titulo);
            Controls.Add(produto);
            Controls.Add(cbProduto);
            Controls.Add(quantidade);
            Controls.Add(txtQuantidade);
            Controls.Add(motivo);
            Controls.Add(txtMotivo);
            Controls.Add(entrada);
            Controls.Add(saida);
            Controls.Add(tabela);
        }

        private void CarregarEstoque()
        {
            try
            {
                tabela.DataSource = estoqueDAO.Listar();

                if (tabela.Columns.Contains("id_produto"))
                    tabela.Columns["id_produto"]!.Visible = false;

                tabela.Columns["produto"]!.HeaderText = "Produto";
                tabela.Columns["codigo_barras"]!.HeaderText = "Código de barras";
                tabela.Columns["categoria"]!.HeaderText = "Categoria";
                tabela.Columns["quantidade"]!.HeaderText = "Quantidade";
                tabela.Columns["estoque_minimo"]!.HeaderText = "Estoque mínimo";
                tabela.Columns["situacao"]!.HeaderText = "Situação";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao carregar estoque: " + ex.Message,
                    "PaperPro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void CarregarProdutos()
        {
            try
            {
                DataTable produtos = estoqueDAO.Listar();

                cbProduto.DataSource = produtos;
                cbProduto.DisplayMember = "produto";
                cbProduto.ValueMember = "id_produto";
                cbProduto.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao carregar produtos: " + ex.Message,
                    "PaperPro"
                );
            }
        }

        private void RegistrarMovimentacao(string tipo)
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

            if (string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                MessageBox.Show("Informe o motivo da movimentação.");
                return;
            }

            try
            {
                int idProduto = Convert.ToInt32(cbProduto.SelectedValue);

                estoqueDAO.Movimentar(
                    idProduto,
                    ID_USUARIO,
                    tipo,
                    quantidade,
                    txtMotivo.Text.Trim()
                );

                MessageBox.Show(
                    tipo == "ENTRADA"
                        ? "Entrada registrada com sucesso!"
                        : "Saída registrada com sucesso!",
                    "PaperPro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtQuantidade.Clear();
                txtMotivo.Clear();
                cbProduto.SelectedIndex = -1;

                CarregarEstoque();
                CarregarProdutos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Não foi possível registrar a movimentação:\n" + ex.Message,
                    "PaperPro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
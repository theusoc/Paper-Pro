using System;
using System.Drawing;
using System.Windows.Forms;
using PaperPro.DAO;

namespace PaperPro.Forms
{
    public class FornecedoresForm : Form
    {
        private TextBox txtRazaoSocial = null!;
        private TextBox txtNomeFantasia = null!;
        private TextBox txtCnpj = null!;
        private TextBox txtTelefone = null!;
        private TextBox txtEmail = null!;
        private TextBox txtEndereco = null!;
        private TextBox txtPesquisa = null!;

        private DataGridView tabela = null!;

        private int idSelecionado = 0;

        private FornecedorDAO fornecedorDAO = new FornecedorDAO();

        public FornecedoresForm()
        {
            ConfigurarTela();
            CarregarFornecedores();
        }

        private void ConfigurarTela()
        {
            Text = "PaperPro - Gerenciamento de Fornecedores";
            Size = new Size(1050, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);

            Label titulo = new Label();
            titulo.Text = "Gerenciamento de Fornecedores";
            titulo.Font = new Font("Arial", 20, FontStyle.Bold);
            titulo.Location = new Point(25, 20);
            titulo.AutoSize = true;

            Controls.Add(titulo);

            CriarLabel("Razão Social:", 30, 85);
            txtRazaoSocial = CriarCampo(30, 110, 300);

            CriarLabel("Nome Fantasia:", 370, 85);
            txtNomeFantasia = CriarCampo(370, 110, 300);

            CriarLabel("CNPJ:", 710, 85);
            txtCnpj = CriarCampo(710, 110, 280);

            CriarLabel("Telefone:", 30, 160);
            txtTelefone = CriarCampo(30, 185, 300);

            CriarLabel("E-mail:", 370, 160);
            txtEmail = CriarCampo(370, 185, 300);

            CriarLabel("Endereço:", 710, 160);
            txtEndereco = CriarCampo(710, 185, 280);

            Button btnCadastrar = CriarBotao(
                "CADASTRAR", 30, 240, Color.FromArgb(40, 140, 90));
            btnCadastrar.Click += Cadastrar_Click;

            Button btnAtualizar = CriarBotao(
                "ATUALIZAR", 190, 240, Color.FromArgb(40, 110, 170));
            btnAtualizar.Click += Atualizar_Click;

            Button btnExcluir = CriarBotao(
                "EXCLUIR", 350, 240, Color.FromArgb(180, 60, 60));
            btnExcluir.Click += Excluir_Click;

            Button btnLimpar = CriarBotao(
                "LIMPAR", 510, 240, Color.FromArgb(100, 100, 100));
            btnLimpar.Click += Limpar_Click;

            CriarLabel("Pesquisar fornecedor:", 30, 305);
            txtPesquisa = CriarCampo(30, 330, 400);
            txtPesquisa.TextChanged += TxtPesquisa_TextChanged;

            tabela = new DataGridView();
            tabela.Location = new Point(30, 390);
            tabela.Size = new Size(960, 260);
            tabela.ReadOnly = true;
            tabela.AllowUserToAddRows = false;
            tabela.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabela.MultiSelect = false;
            tabela.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabela.BackgroundColor = Color.White;
            tabela.SelectionChanged += Tabela_SelectionChanged;

            Controls.Add(tabela);
        }

        private void CriarLabel(string texto, int x, int y)
        {
            Label label = new Label();
            label.Text = texto;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            label.Font = new Font("Arial", 10);

            Controls.Add(label);
        }

        private TextBox CriarCampo(int x, int y, int largura)
        {
            TextBox campo = new TextBox();
            campo.Location = new Point(x, y);
            campo.Width = largura;
            campo.Font = new Font("Arial", 10);

            Controls.Add(campo);

            return campo;
        }

        private Button CriarBotao(
            string texto,
            int x,
            int y,
            Color cor)
        {
            Button botao = new Button();
            botao.Text = texto;
            botao.Location = new Point(x, y);
            botao.Size = new Size(145, 38);
            botao.BackColor = cor;
            botao.ForeColor = Color.White;
            botao.FlatStyle = FlatStyle.Flat;
            botao.FlatAppearance.BorderSize = 0;

            Controls.Add(botao);

            return botao;
        }

        private void CarregarFornecedores()
        {
            tabela.DataSource = fornecedorDAO.Listar();

            DefinirCabecalho("id_fornecedor", "ID");
            DefinirCabecalho("razao_social", "Razão Social");
            DefinirCabecalho("nome_fantasia", "Nome Fantasia");
            DefinirCabecalho("cnpj", "CNPJ");
            DefinirCabecalho("telefone", "Telefone");
            DefinirCabecalho("email", "E-mail");
            DefinirCabecalho("endereco", "Endereço");
        }

        private void DefinirCabecalho(string coluna, string titulo)
        {
            if (tabela.Columns.Contains(coluna))
            {
                DataGridViewColumn? colunaEncontrada = tabela.Columns[coluna];

                if (colunaEncontrada != null)
                    colunaEncontrada.HeaderText = titulo;
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtRazaoSocial.Text) ||
                string.IsNullOrWhiteSpace(txtCnpj.Text))
            {
                MessageBox.Show(
                    "Preencha a razão social e o CNPJ.");
                return false;
            }

            return true;
        }

        private void Cadastrar_Click(object? sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            try
            {
                fornecedorDAO.Cadastrar(
                    txtRazaoSocial.Text.Trim(),
                    txtNomeFantasia.Text.Trim(),
                    txtCnpj.Text.Trim(),
                    txtTelefone.Text.Trim(),
                    txtEmail.Text.Trim(),
                    txtEndereco.Text.Trim()
                );

                MessageBox.Show("Fornecedor cadastrado com sucesso!");

                CarregarFornecedores();
                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao cadastrar fornecedor:\n" + ex.Message);
            }
        }

        private void Atualizar_Click(object? sender, EventArgs e)
        {
            if (idSelecionado == 0)
            {
                MessageBox.Show("Selecione um fornecedor na tabela.");
                return;
            }

            if (!ValidarCampos())
                return;

            try
            {
                fornecedorDAO.Atualizar(
                    idSelecionado,
                    txtRazaoSocial.Text.Trim(),
                    txtNomeFantasia.Text.Trim(),
                    txtCnpj.Text.Trim(),
                    txtTelefone.Text.Trim(),
                    txtEmail.Text.Trim(),
                    txtEndereco.Text.Trim()
                );

                MessageBox.Show("Fornecedor atualizado com sucesso!");

                CarregarFornecedores();
                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao atualizar fornecedor:\n" + ex.Message);
            }
        }

        private void Excluir_Click(object? sender, EventArgs e)
        {
            if (idSelecionado == 0)
            {
                MessageBox.Show("Selecione um fornecedor na tabela.");
                return;
            }

            DialogResult resposta = MessageBox.Show(
                "Deseja realmente excluir este fornecedor?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resposta != DialogResult.Yes)
                return;

            try
            {
                fornecedorDAO.Excluir(idSelecionado);

                MessageBox.Show("Fornecedor excluído com sucesso!");

                CarregarFornecedores();
                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao excluir fornecedor:\n" + ex.Message);
            }
        }

        private void TxtPesquisa_TextChanged(object? sender, EventArgs e)
        {
            tabela.DataSource = fornecedorDAO.Buscar(txtPesquisa.Text.Trim());
        }

        private void Tabela_SelectionChanged(object? sender, EventArgs e)
        {
            DataGridViewRow? linha = tabela.CurrentRow;

            if (linha == null || linha.DataBoundItem == null)
                return;

            object? valorId = linha.Cells["id_fornecedor"].Value;

            if (valorId == null || valorId == DBNull.Value)
                return;

            idSelecionado = Convert.ToInt32(valorId);

            txtRazaoSocial.Text =
                linha.Cells["razao_social"].Value?.ToString() ?? string.Empty;

            txtNomeFantasia.Text =
                linha.Cells["nome_fantasia"].Value?.ToString() ?? string.Empty;

            txtCnpj.Text =
                linha.Cells["cnpj"].Value?.ToString() ?? string.Empty;

            txtTelefone.Text =
                linha.Cells["telefone"].Value?.ToString() ?? string.Empty;

            txtEmail.Text =
                linha.Cells["email"].Value?.ToString() ?? string.Empty;

            txtEndereco.Text =
                linha.Cells["endereco"].Value?.ToString() ?? string.Empty;
        }

        private void Limpar_Click(object? sender, EventArgs e)
        {
            LimparCampos();
        }

        private void LimparCampos()
        {
            idSelecionado = 0;

            txtRazaoSocial.Clear();
            txtNomeFantasia.Clear();
            txtCnpj.Clear();
            txtTelefone.Clear();
            txtEmail.Clear();
            txtEndereco.Clear();

            tabela.ClearSelection();
        }
    }
}
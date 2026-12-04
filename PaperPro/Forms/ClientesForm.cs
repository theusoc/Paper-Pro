using System;
using System.Drawing;
using System.Windows.Forms;
using PaperPro.DAO;

namespace PaperPro.Forms
{
    public class ClientesForm : Form
    {
        private TextBox txtNome = null!;
        private TextBox txtCpf = null!;
        private TextBox txtTelefone = null!;
        private TextBox txtEmail = null!;
        private TextBox txtEndereco = null!;
        private TextBox txtPesquisa = null!;

        private DataGridView tabela = null!;

        private int idSelecionado = 0;

        private ClienteDAO clienteDAO = new ClienteDAO();

        public ClientesForm()
        {
            ConfigurarTela();
            CarregarClientes();
        }

        private void ConfigurarTela()
        {
            Text = "PaperPro - Cadastro de Clientes";
            Size = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            Label titulo = new Label();
            titulo.Text = "GERENCIAMENTO DE CLIENTES";
            titulo.Font = new Font("Arial", 19, FontStyle.Bold);
            titulo.Location = new Point(25, 20);
            titulo.AutoSize = true;
            Controls.Add(titulo);

            CriarLabel("Nome:", 25, 85);
            txtNome = CriarCampo(25, 110, 280);

            CriarLabel("CPF:", 330, 85);
            txtCpf = CriarCampo(330, 110, 220);

            CriarLabel("Telefone:", 575, 85);
            txtTelefone = CriarCampo(575, 110, 220);

            CriarLabel("E-mail:", 25, 155);
            txtEmail = CriarCampo(25, 180, 280);

            CriarLabel("Endereço:", 330, 155);
            txtEndereco = CriarCampo(330, 180, 465);

            CriarBotao("CADASTRAR", 25, 230, Cadastrar_Click);
            CriarBotao("ATUALIZAR", 175, 230, Atualizar_Click);
            CriarBotao("EXCLUIR", 325, 230, Excluir_Click);
            CriarBotao("LIMPAR", 475, 230, Limpar_Click);

            txtPesquisa = new TextBox();
            txtPesquisa.Location = new Point(25, 295);
            txtPesquisa.Size = new Size(400, 28);
            txtPesquisa.PlaceholderText = "Pesquisar por nome ou CPF...";
            txtPesquisa.TextChanged += TxtPesquisa_TextChanged;
            Controls.Add(txtPesquisa);

            tabela = new DataGridView();
            tabela.Location = new Point(25, 340);
            tabela.Size = new Size(925, 240);
            tabela.ReadOnly = true;
            tabela.AllowUserToAddRows = false;
            tabela.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabela.MultiSelect = false;
            tabela.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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
            campo.Size = new Size(largura, 28);
            Controls.Add(campo);
            return campo;
        }

        private void CriarBotao(
            string texto,
            int x,
            int y,
            EventHandler evento)
        {
            Button botao = new Button();
            botao.Text = texto;
            botao.Location = new Point(x, y);
            botao.Size = new Size(135, 38);
            botao.Click += evento;
            Controls.Add(botao);
        }

        private void CarregarClientes()
        {
            tabela.DataSource = clienteDAO.Listar();
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtCpf.Text))
            {
                MessageBox.Show("Nome e CPF são obrigatórios.");
                return false;
            }

            return true;
        }

        private void Cadastrar_Click(object? sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                clienteDAO.Cadastrar(
                    txtNome.Text.Trim(),
                    txtCpf.Text.Trim(),
                    txtTelefone.Text.Trim(),
                    txtEmail.Text.Trim(),
                    txtEndereco.Text.Trim()
                );

                MessageBox.Show("Cliente cadastrado com sucesso!");

                LimparCampos();
                CarregarClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar: " + ex.Message);
            }
        }

        private void Atualizar_Click(object? sender, EventArgs e)
        {
            if (idSelecionado == 0)
            {
                MessageBox.Show("Selecione um cliente na tabela.");
                return;
            }

            if (!ValidarCampos()) return;

            try
            {
                clienteDAO.Atualizar(
                    idSelecionado,
                    txtNome.Text.Trim(),
                    txtCpf.Text.Trim(),
                    txtTelefone.Text.Trim(),
                    txtEmail.Text.Trim(),
                    txtEndereco.Text.Trim()
                );

                MessageBox.Show("Cliente atualizado!");

                LimparCampos();
                CarregarClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar: " + ex.Message);
            }
        }

        private void Excluir_Click(object? sender, EventArgs e)
        {
            if (idSelecionado == 0)
            {
                MessageBox.Show("Selecione um cliente na tabela.");
                return;
            }

            DialogResult resposta = MessageBox.Show(
                "Deseja realmente excluir este cliente?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resposta == DialogResult.Yes)
            {
                try
                {
                    clienteDAO.Excluir(idSelecionado);

                    MessageBox.Show("Cliente excluído!");

                    LimparCampos();
                    CarregarClientes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao excluir: " + ex.Message);
                }
            }
        }

        private void TxtPesquisa_TextChanged(object? sender, EventArgs e)
        {
            tabela.DataSource = clienteDAO.Buscar(txtPesquisa.Text.Trim());
        }

        private void Tabela_SelectionChanged(object? sender, EventArgs e)
        {
            DataGridViewRow? linha = tabela.CurrentRow;

            if (linha == null || linha.DataBoundItem == null)
                return;

            object? valorId = linha.Cells["id_cliente"].Value;

            if (valorId == null || valorId == DBNull.Value)
                return;

            idSelecionado = Convert.ToInt32(valorId);

            txtNome.Text = linha.Cells["nome"].Value?.ToString() ?? string.Empty;
            txtCpf.Text = linha.Cells["cpf"].Value?.ToString() ?? string.Empty;
            txtTelefone.Text = linha.Cells["telefone"].Value?.ToString() ?? string.Empty;
            txtEmail.Text = linha.Cells["email"].Value?.ToString() ?? string.Empty;
            txtEndereco.Text = linha.Cells["endereco"].Value?.ToString() ?? string.Empty;
        }

        private void Limpar_Click(object? sender, EventArgs e)
        {
            LimparCampos();
        }

        private void LimparCampos()
        {
            idSelecionado = 0;

            txtNome.Clear();
            txtCpf.Clear();
            txtTelefone.Clear();
            txtEmail.Clear();
            txtEndereco.Clear();

            tabela.ClearSelection();
        }
    }
}
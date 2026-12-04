using System;
using System.Drawing;
using System.Windows.Forms;
using PaperPro.DAO;

namespace PaperPro.Forms
{
    public class CategoriasForm : Form
    {
        private TextBox txtNome = null!;
        private TextBox txtDescricao = null!;
        private TextBox txtPesquisa = null!;
        private DataGridView tabela = null!;

        private int idSelecionado = 0;

        private CategoriaDAO categoriaDAO = new CategoriaDAO();

        public CategoriasForm()
        {
            ConfigurarTela();
            CarregarCategorias();
        }

        private void ConfigurarTela()
        {
            Text = "PaperPro - Gerenciamento de Categorias";
            Size = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);

            Label titulo = new Label();
            titulo.Text = "GERENCIAMENTO DE CATEGORIAS";
            titulo.Font = new Font("Arial", 19, FontStyle.Bold);
            titulo.Location = new Point(25, 20);
            titulo.AutoSize = true;
            Controls.Add(titulo);

            CriarLabel("Nome da categoria:", 30, 85);
            txtNome = CriarCampo(30, 110, 350);

            CriarLabel("Descrição:", 420, 85);
            txtDescricao = CriarCampo(420, 110, 400);

            CriarBotao("CADASTRAR", 30, 175, Cadastrar_Click);
            CriarBotao("ATUALIZAR", 180, 175, Atualizar_Click);
            CriarBotao("EXCLUIR", 330, 175, Excluir_Click);
            CriarBotao("LIMPAR", 480, 175, Limpar_Click);

            txtPesquisa = new TextBox();
            txtPesquisa.Location = new Point(30, 245);
            txtPesquisa.Size = new Size(400, 28);
            txtPesquisa.PlaceholderText = "Pesquisar categoria...";
            txtPesquisa.TextChanged += TxtPesquisa_TextChanged;
            Controls.Add(txtPesquisa);

            tabela = new DataGridView();
            tabela.Location = new Point(30, 295);
            tabela.Size = new Size(790, 220);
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
            campo.Width = largura;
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

        private void CarregarCategorias()
        {
            tabela.DataSource = categoriaDAO.Listar();

            DefinirCabecalho("id_categoria", "ID");
            DefinirCabecalho("nome", "Nome");
            DefinirCabecalho("descricao", "Descrição");
        }

        private void DefinirCabecalho(string coluna, string titulo)
        {
            if (tabela.Columns.Contains(coluna))
            {
                DataGridViewColumn? encontrada = tabela.Columns[coluna];

                if (encontrada != null)
                    encontrada.HeaderText = titulo;
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Informe o nome da categoria.");
                return false;
            }

            return true;
        }

        private void Cadastrar_Click(object? sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                categoriaDAO.Cadastrar(
                    txtNome.Text.Trim(),
                    txtDescricao.Text.Trim()
                );

                MessageBox.Show("Categoria cadastrada com sucesso!");

                CarregarCategorias();
                LimparCampos();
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
                MessageBox.Show("Selecione uma categoria.");
                return;
            }

            if (!ValidarCampos()) return;

            try
            {
                categoriaDAO.Atualizar(
                    idSelecionado,
                    txtNome.Text.Trim(),
                    txtDescricao.Text.Trim()
                );

                MessageBox.Show("Categoria atualizada!");

                CarregarCategorias();
                LimparCampos();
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
                MessageBox.Show("Selecione uma categoria.");
                return;
            }

            DialogResult resposta = MessageBox.Show(
                "Deseja realmente excluir esta categoria?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resposta != DialogResult.Yes) return;

            try
            {
                categoriaDAO.Excluir(idSelecionado);

                MessageBox.Show("Categoria excluída!");

                CarregarCategorias();
                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao excluir: " + ex.Message);
            }
        }

        private void TxtPesquisa_TextChanged(object? sender, EventArgs e)
        {
            tabela.DataSource = categoriaDAO.Buscar(txtPesquisa.Text.Trim());
        }

        private void Tabela_SelectionChanged(object? sender, EventArgs e)
        {
            DataGridViewRow? linha = tabela.CurrentRow;

            if (linha == null || linha.DataBoundItem == null)
                return;

            object? valorId = linha.Cells["id_categoria"].Value;

            if (valorId == null || valorId == DBNull.Value)
                return;

            idSelecionado = Convert.ToInt32(valorId);

            txtNome.Text =
                linha.Cells["nome"].Value?.ToString() ?? string.Empty;

            txtDescricao.Text =
                linha.Cells["descricao"].Value?.ToString() ?? string.Empty;
        }

        private void Limpar_Click(object? sender, EventArgs e)
        {
            LimparCampos();
        }

        private void LimparCampos()
        {
            idSelecionado = 0;

            txtNome.Clear();
            txtDescricao.Clear();

            tabela.ClearSelection();
        }
    }
}
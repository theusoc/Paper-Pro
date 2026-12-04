using System;
using System.Drawing;
using System.Windows.Forms;
using PaperPro.DAO;

namespace PaperPro.Forms
{
    public class ProdutosForm : Form
    {
        private TextBox txtNome = null!;
        private TextBox txtDescricao = null!;
        private TextBox txtCodigo = null!;
        private TextBox txtCusto = null!;
        private TextBox txtVenda = null!;
        private TextBox txtMinimo = null!;
        private TextBox txtPesquisa = null!;

        private ComboBox cmbCategoria = null!;
        private DataGridView tabela = null!;

        private int idSelecionado = 0;

        private ProdutoDAO produtoDAO = new ProdutoDAO();

        public ProdutosForm()
        {
            ConfigurarTela();
            CarregarCategorias();
            CarregarProdutos();
        }

        private void ConfigurarTela()
        {
            Text = "PaperPro - Gerenciamento de Produtos";
            Size = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            Label titulo = new Label();
            titulo.Text = "GERENCIAMENTO DE PRODUTOS";
            titulo.Font = new Font("Arial", 19, FontStyle.Bold);
            titulo.Location = new Point(25, 20);
            titulo.AutoSize = true;
            Controls.Add(titulo);

            CriarLabel("Nome:", 25, 75);
            txtNome = CriarCampo(25, 100, 280);

            CriarLabel("Categoria:", 330, 75);

            cmbCategoria = new ComboBox();
            cmbCategoria.Location = new Point(330, 100);
            cmbCategoria.Width = 220;
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            Controls.Add(cmbCategoria);

            CriarLabel("Código de barras:", 575, 75);
            txtCodigo = CriarCampo(575, 100, 220);

            CriarLabel("Descrição:", 25, 145);
            txtDescricao = CriarCampo(25, 170, 525);

            CriarLabel("Preço de custo:", 575, 145);
            txtCusto = CriarCampo(575, 170, 150);

            CriarLabel("Preço de venda:", 750, 145);
            txtVenda = CriarCampo(750, 170, 150);

            CriarLabel("Estoque mínimo:", 925, 145);
            txtMinimo = CriarCampo(925, 170, 130);

            CriarBotao("CADASTRAR", 25, 225, Cadastrar_Click);
            CriarBotao("ATUALIZAR", 175, 225, Atualizar_Click);
            CriarBotao("EXCLUIR", 325, 225, Excluir_Click);
            CriarBotao("LIMPAR", 475, 225, Limpar_Click);

            txtPesquisa = new TextBox();
            txtPesquisa.Location = new Point(25, 290);
            txtPesquisa.Size = new Size(400, 28);
            txtPesquisa.PlaceholderText = "Pesquisar por nome ou código...";
            txtPesquisa.TextChanged += TxtPesquisa_TextChanged;
            Controls.Add(txtPesquisa);

            tabela = new DataGridView();
            tabela.Location = new Point(25, 335);
            tabela.Size = new Size(1030, 290);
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
            cmbCategoria.DataSource = produtoDAO.ListarCategorias();
            cmbCategoria.DisplayMember = "nome";
            cmbCategoria.ValueMember = "id_categoria";
            cmbCategoria.SelectedIndex = -1;
        }

        private void CarregarProdutos()
        {
            tabela.DataSource = produtoDAO.Listar();
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                cmbCategoria.SelectedIndex < 0 ||
                cmbCategoria.SelectedValue == null)
            {
                MessageBox.Show("Informe o nome e a categoria.");
                return false;
            }

            if (!decimal.TryParse(txtCusto.Text, out decimal custo) ||
                !decimal.TryParse(txtVenda.Text, out decimal venda) ||
                !int.TryParse(txtMinimo.Text, out int minimo))
            {
                MessageBox.Show("Informe preços e estoque mínimo válidos.");
                return false;
            }

            if (custo < 0 || venda < 0 || minimo < 0)
            {
                MessageBox.Show("Os valores não podem ser negativos.");
                return false;
            }

            return true;
        }

        private void Cadastrar_Click(object? sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                produtoDAO.Cadastrar(
                    Convert.ToInt32(cmbCategoria.SelectedValue),
                    txtNome.Text.Trim(),
                    txtDescricao.Text.Trim(),
                    txtCodigo.Text.Trim(),
                    decimal.Parse(txtCusto.Text),
                    decimal.Parse(txtVenda.Text),
                    int.Parse(txtMinimo.Text)
                );

                MessageBox.Show("Produto cadastrado com sucesso!");

                LimparCampos();
                CarregarProdutos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar produto: " + ex.Message);
            }
        }

        private void Atualizar_Click(object? sender, EventArgs e)
        {
            if (idSelecionado == 0)
            {
                MessageBox.Show("Selecione um produto na tabela.");
                return;
            }

            if (!ValidarCampos()) return;

            try
            {
                produtoDAO.Atualizar(
                    idSelecionado,
                    Convert.ToInt32(cmbCategoria.SelectedValue),
                    txtNome.Text.Trim(),
                    txtDescricao.Text.Trim(),
                    txtCodigo.Text.Trim(),
                    decimal.Parse(txtCusto.Text),
                    decimal.Parse(txtVenda.Text),
                    int.Parse(txtMinimo.Text)
                );

                MessageBox.Show("Produto atualizado!");

                LimparCampos();
                CarregarProdutos();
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
                MessageBox.Show("Selecione um produto.");
                return;
            }

            if (MessageBox.Show(
                "Deseja excluir este produto?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    produtoDAO.Excluir(idSelecionado);

                    MessageBox.Show("Produto excluído!");

                    LimparCampos();
                    CarregarProdutos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao excluir: " + ex.Message);
                }
            }
        }

        private void TxtPesquisa_TextChanged(object? sender, EventArgs e)
        {
            tabela.DataSource = produtoDAO.Buscar(txtPesquisa.Text.Trim());
        }

        private void Tabela_SelectionChanged(object? sender, EventArgs e)
        {
            DataGridViewRow? linha = tabela.CurrentRow;

            if (linha == null || linha.DataBoundItem == null)
                return;

            object? valorId = linha.Cells["id_produto"].Value;

            if (valorId == null || valorId == DBNull.Value)
                return;

            idSelecionado = Convert.ToInt32(valorId);

            txtNome.Text = linha.Cells["nome"].Value?.ToString() ?? string.Empty;
            txtDescricao.Text = linha.Cells["descricao"].Value?.ToString() ?? string.Empty;
            txtCodigo.Text = linha.Cells["codigo_barras"].Value?.ToString() ?? string.Empty;

            txtCusto.Text = linha.Cells["preco_custo"].Value?.ToString() ?? string.Empty;
            txtVenda.Text = linha.Cells["preco_venda"].Value?.ToString() ?? string.Empty;
            txtMinimo.Text = linha.Cells["estoque_minimo"].Value?.ToString() ?? string.Empty;

            cmbCategoria.Text = linha.Cells["categoria"].Value?.ToString() ?? string.Empty;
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
            txtCodigo.Clear();
            txtCusto.Clear();
            txtVenda.Clear();
            txtMinimo.Clear();

            cmbCategoria.SelectedIndex = -1;

            tabela.ClearSelection();
        }
    }
}
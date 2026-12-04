using System;
using System.Drawing;
using System.Windows.Forms;
using PaperPro.DAO;
using PaperPro.Forms;

namespace PaperPro
{
    public partial class Form1 : Form
    {
        private TextBox txtEmail = null!;
        private TextBox txtSenha = null!;
        private Button btnEntrar = null!;

        public Form1()
        {
            InitializeComponent();
            ConfigurarTela();
        }

        private void ConfigurarTela()
        {
            this.Text = "PaperPro - Login";
            this.Size = new Size(420, 330);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label titulo = new Label();
            titulo.Text = "PAPERPRO";
            titulo.Font = new Font("Arial", 22, FontStyle.Bold);
            titulo.AutoSize = true;
            titulo.Location = new Point(125, 25);

            Label lblEmail = new Label();
            lblEmail.Text = "E-mail:";
            lblEmail.Location = new Point(55, 100);
            lblEmail.AutoSize = true;

            txtEmail = new TextBox();
            txtEmail.Location = new Point(55, 125);
            txtEmail.Width = 290;

            Label lblSenha = new Label();
            lblSenha.Text = "Senha:";
            lblSenha.Location = new Point(55, 165);
            lblSenha.AutoSize = true;

            txtSenha = new TextBox();
            txtSenha.Location = new Point(55, 190);
            txtSenha.Width = 290;
            txtSenha.UseSystemPasswordChar = true;

            btnEntrar = new Button();
            btnEntrar.Text = "ENTRAR";
            btnEntrar.Location = new Point(55, 235);
            btnEntrar.Size = new Size(290, 35);
            btnEntrar.Click += BtnEntrar_Click;

            this.Controls.Add(titulo);
            this.Controls.Add(lblEmail);
            this.Controls.Add(txtEmail);
            this.Controls.Add(lblSenha);
            this.Controls.Add(txtSenha);
            this.Controls.Add(btnEntrar);
        }

        private void BtnEntrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MessageBox.Show("Preencha o e-mail e a senha.");
                return;
            }

            try
            {
                UsuarioDAO usuarioDAO = new UsuarioDAO();

                bool acessoPermitido = usuarioDAO.ValidarLogin(
                    txtEmail.Text.Trim(),
                    txtSenha.Text
                );

                if (acessoPermitido)
                {
                    this.Hide();

                    using (MenuPrincipal menu = new MenuPrincipal())
                    {
                        menu.ShowDialog();
                    }

                    this.Close();
                }
                else
                {
                    MessageBox.Show("E-mail ou senha incorretos.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao realizar login:\n" + ex.Message
                );
            }
        }
    }
}
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PaperPro.Forms
{
    public class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            ConfigurarTela();
        }

        private void ConfigurarTela()
        {
            Text = "PaperPro - Painel Principal";
            Size = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);

            Panel lateral = new Panel();
            lateral.Dock = DockStyle.Left;
            lateral.Width = 210;
            lateral.BackColor = Color.FromArgb(25, 45, 70);

            Label logo = new Label();
            logo.Text = "PAPERPRO";
            logo.ForeColor = Color.White;
            logo.Font = new Font("Arial", 20, FontStyle.Bold);
            logo.Location = new Point(25, 30);
            logo.AutoSize = true;
            lateral.Controls.Add(logo);

            Label subtitulo = new Label();
            subtitulo.Text = "Sistema de Papelaria";
            subtitulo.ForeColor = Color.LightGray;
            subtitulo.Location = new Point(27, 70);
            subtitulo.AutoSize = true;
            lateral.Controls.Add(subtitulo);

            string[] modulos =
            {
                "Clientes",
                "Produtos",
                "Categorias",
                "Fornecedores",
                "Estoque",
                "Vendas",
                "Compras",
                "Relatórios"
            };

            int posicao = 125;

            foreach (string modulo in modulos)
            {
                Button botao = new Button();
                botao.Text = modulo;
                botao.Width = 180;
                botao.Height = 38;
                botao.Left = 15;
                botao.Top = posicao;
                botao.FlatStyle = FlatStyle.Flat;
                botao.FlatAppearance.BorderSize = 0;
                botao.BackColor = Color.FromArgb(38, 65, 95);
                botao.ForeColor = Color.White;
                botao.Font = new Font("Arial", 10);

                botao.Click += (sender, e) =>
                {
                    if (modulo == "Clientes")
                    {
                        using (ClientesForm tela = new ClientesForm())
                            tela.ShowDialog();
                    }
                    else if (modulo == "Produtos")
                    {
                        using (ProdutosForm tela = new ProdutosForm())
                            tela.ShowDialog();
                    }
                    else if (modulo == "Categorias")
                    {
                        using (CategoriasForm tela = new CategoriasForm())
                            tela.ShowDialog();
                    }
                    else if (modulo == "Fornecedores")
                    {
                        using (FornecedoresForm tela = new FornecedoresForm())
                            tela.ShowDialog();
                    }
                    else if (modulo == "Estoque")
                    {
                        using (EstoqueForm tela = new EstoqueForm())
                            tela.ShowDialog();
                    }
                    else if (modulo == "Vendas")
                    {
                        using (VendasForm tela = new VendasForm())
                            tela.ShowDialog();
                    }
                    else if (modulo == "Compras")
                    {
                        using (ComprasForm tela = new ComprasForm())
                            tela.ShowDialog();
                    }
                    else if (modulo == "Relatórios")
                    {
                        using (RelatoriosForm tela = new RelatoriosForm())
                            tela.ShowDialog();
                    }
                };

                lateral.Controls.Add(botao);
                posicao += 48;
            }

            Button sair = new Button();
            sair.Text = "Sair do sistema";
            sair.Width = 180;
            sair.Height = 35;
            sair.Left = 15;
            sair.Top = 535;
            sair.BackColor = Color.FromArgb(170, 55, 55);
            sair.ForeColor = Color.White;
            sair.FlatStyle = FlatStyle.Flat;
            sair.FlatAppearance.BorderSize = 0;
            sair.Click += (sender, e) => Close();

            lateral.Controls.Add(sair);

            Label titulo = new Label();
            titulo.Text = "Painel de Controle";
            titulo.Font = new Font("Arial", 23, FontStyle.Bold);
            titulo.ForeColor = Color.FromArgb(35, 50, 70);
            titulo.Location = new Point(250, 45);
            titulo.AutoSize = true;

            Label boasVindas = new Label();
            boasVindas.Text = "Bem-vindo ao sistema PaperPro!";
            boasVindas.Font = new Font("Arial", 13);
            boasVindas.ForeColor = Color.Gray;
            boasVindas.Location = new Point(253, 95);
            boasVindas.AutoSize = true;

            Controls.Add(lateral);
            Controls.Add(titulo);
            Controls.Add(boasVindas);
        }
    }
}
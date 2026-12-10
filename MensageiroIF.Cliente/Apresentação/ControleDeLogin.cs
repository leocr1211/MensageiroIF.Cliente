using MensageiroIF.Dominio;
using MensageiroIF.Funcoes;
using System;
using System.Windows.Forms;

namespace MensageiroIF.Cliente.Apresentação
{
    public partial class ControleDeLogin : UserControl
    {
        public string NomeDoUsuario
        {
            get { return txtNomedoUsuario.Text; }
            set { txtNomedoUsuario.Text = value; }
        }

        public string SenhaDoUsuario
        {
            get { return txtSenhaDoUsuario.Text; }
            set { txtSenhaDoUsuario.Text = value; }
        }

        public ControleDeLogin()
        {
            InitializeComponent();
        }

        private void btnEntra_Click(object sender, EventArgs e)
        {
            try
            {
                string nome = FuncoesUsuario.Autenticar(NomeDoUsuario, SenhaDoUsuario);
                if (nome == null)
                {
                    MessageBox.Show("Usuário ou senha incorretos.");
                    return;
                }

                Form telaLogin = FindForm();
                FormEnvio telaChat = new FormEnvio(Program.Servico, new Usuario(nome));
                telaChat.FormClosed += (s, args) => telaLogin.Close();

                FuncoesEventos.RegistrarEntrada(nome);
                SenhaDoUsuario = "";
                telaLogin.Hide();
                telaChat.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível entrar: " + ex.Message);
            }
        }

        private void btnCasdastra_Click(object sender, EventArgs e)
        {
            try
            {
                string nome = NomeDoUsuario.Trim();
                FuncoesUsuario.Cadastrar(nome, SenhaDoUsuario);
                FuncoesEventos.RegistrarCadastro(nome);
                MessageBox.Show("Cadastro realizado!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ControleDeLogin_Load(object sender, EventArgs e)
        {

        }
    }
}

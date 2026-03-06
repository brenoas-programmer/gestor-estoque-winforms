using Gestao_Empresa;
using Gestao_Empresa.Services;
using Microsoft.VisualBasic.ApplicationServices;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;
using System.Security.Principal;

namespace Aula
{
    public partial class TelaLogin : Form
    {
        private UsuarioService service = new UsuarioService();
        public TelaLogin()
        {
            InitializeComponent();
        }

        private void logar()
        {
            string login = txtLogin.Text.Trim();
            string senhaDigitada = txtSenha.Text.Trim();

            if (login == string.Empty || senhaDigitada == string.Empty)
            {
                MessageBox.Show("Preencha todos os campos");
                return;
            }

            var (ok, idUser, nomeUser) = service.Logar(login, senhaDigitada);

            if (ok)
            {
                User.idU = idUser;
                User.nomeU = nomeUser;

                TelaInicio tela = new TelaInicio();
                tela.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Login ou senha inválidos");
            }
        }

        private void chkMostrar_CheckedChanged_1(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar = !chkMostrar.Checked;
        }

        private void btnLogar_Click_1(object sender, EventArgs e)
        {
            logar();
        }

        private void lklCriarC_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var telaC = new TelaCadastro();
            telaC.Show();
            this.Close();
        }
    }
}
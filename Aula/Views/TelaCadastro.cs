using BCrypt.Net;
using Gestao_Empresa;
using Microsoft.VisualBasic.Logging;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Aula
{
    public partial class TelaCadastro : Form
    {
        string bd = Conexao.Bd;
        public TelaCadastro()
        {
            InitializeComponent();
        }
        private bool cadastrar()
        {
            if (!ValidarCampos())
                return false;

            string username = txtUser.Text.Trim();
            string login = txtCreateL.Text.Trim();
            string password = HashPassword(txtCreateS.Text);

            using (var conection = new MySqlConnection(bd))
            {
                try
                {
                    string sql = "INSERT INTO usuario (nome, login, senha, data_criacao) VALUES (@nome, @login, @senha, NOW())";
                    var cmd = new MySqlCommand(sql, conection);

                    cmd.Parameters.AddWithValue("@nome", username);
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@senha", password);

                    conection.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Cadastro efetuado com sucesso!", "Sucesso");

                    return true;
                }

                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao cadastrar: " + ex.Message);
                    return false;
                }
            }
        }

        private bool ValidarCampos()
        {
            bool valido = true;

            lblErroUser.Text = "";
            lblErroLo.Text = "";
            lblErroSe.Text = "";

            if (txtUser.Text.Trim() == "")
            {
                lblErroUser.Text = "Campo obrigatório";
                lblErroUser.ForeColor = Color.Red;
                valido = false;
            }

            if (txtCreateL.Text.Trim() == "")
            {
                lblErroLo.Text = "Campo obrigatório";
                lblErroLo.ForeColor = Color.Red;
                valido = false;
            }

            if (txtCreateS.Text.Trim() == "")
            {
                lblErroSe.Text = "Campo obrigatório";
                lblErroSe.ForeColor = Color.Red;
                valido = false;
            }

            return valido;
        }

        private string HashPassword(string senha)
        {
            return BCrypt.Net.BCrypt.HashPassword(senha);
        }
        private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            TelaLogin telaL = new TelaLogin();
            telaL.Show();
            this.Hide();
        }

        private void btnCadastrar_Click_1(object sender, EventArgs e)
        {
            if (cadastrar()) /*Escolhi não colocar cadastrar() = true, pois essa sentenca dentro do if ja eh verdadeira*/
            {
                TelaLogin telaL = new TelaLogin();
                telaL.Show();
                this.Close();
            }
        }

        private void chkMostrarSe_CheckedChanged_1(object sender, EventArgs e)
        {
            txtCreateS.UseSystemPasswordChar = !chkMostrarSe.Checked;
        }
    }
}

using Aula;
using Gestao_Empresa.Services;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace Gestao_Empresa
{
    public partial class TelaAlteracoes : Form
    {
        private MovimentacaoService service = new MovimentacaoService();
        private ProdutoService produtoService = new ProdutoService();

        public TelaAlteracoes()
        {
            InitializeComponent();
            carregarDados();
        }

        private void carregarDados()
        {
            dtgAlt.DataSource = produtoService.ListarTodos();
        }

        private void buscarNome()
        {
            string nome = txtNameAlt.Text.Trim();

            if (nome == string.Empty)
            {
                MessageBox.Show("Preencha o campo com um nome válido!",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var resultado = service.BuscarPorNomeUsuario(nome);
            dtgAlt.DataSource = resultado;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            buscarNome();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            var telaI = new TelaInicio();
            telaI.Show();
            this.Close();
        }
    }
}

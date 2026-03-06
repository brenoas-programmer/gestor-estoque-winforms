using Gestao_Empresa;
using Gestao_Empresa.Services;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Aula
{
    public partial class TelaInicio : Form
    {

        private ProdutoService service = new ProdutoService();
        public TelaInicio()
        {
            InitializeComponent();
            carregarDados();
        }

        private void carregarDados()
        {
            dtgProdutos.DataSource = service.ListarTodos();
        }

        private void btnHam_Click(object sender, EventArgs e)
        {
            pnlBarraLateral.Size = new Size(132, 624);
            dtgProdutos.Size = new Size(935, 507);
            btnHam.Visible = false;
            btnHam.Enabled = false;
            btnHam2.Enabled = true;
            btnHam2.Visible = true;
            btnCadTool.Enabled = true;
            btnCadTool.Visible = true;
            btnEstoque.Enabled = true;
            btnEstoque.Visible = true;
            btnLogout.Enabled = true;
            btnLogout.Visible = true;
            btnAlt.Visible = true;
            btnAlt.Enabled = true;

        }

        private void btnHam2_Click(object sender, EventArgs e)
        {
            pnlBarraLateral.Size = new Size(52, 509);
            dtgProdutos.Size = new Size(1016, 507);
            btnHam2.Visible = false;
            btnHam2.Enabled = false;
            btnHam.Enabled = true;
            btnHam.Visible = true;
            btnCadTool.Enabled = false;
            btnCadTool.Visible = false;
            btnEstoque.Enabled = false;
            btnEstoque.Visible = false;
            btnLogout.Enabled = false;
            btnLogout.Visible = false;
            btnAlt.Visible = false;
            btnAlt.Enabled = false;

        }

        private void btnCadTool_Click(object sender, EventArgs e)
        {
            var cadProd = new TelaCadProduto();
            cadProd.Show();
            this.Close();
        }

        private void btnEstoque_Click(object sender, EventArgs e)
        {
            var gesProd = new TelaGestao();
            gesProd.Show();
            this.Close();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAlt_Click(object sender, EventArgs e)
        {
            var altProd = new TelaAlteracoes();
            altProd.Show();
            this.Close();
        }
    }
}

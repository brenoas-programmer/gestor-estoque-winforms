using Aula;
using Gestao_Empresa.Models;
using Gestao_Empresa.Services;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestao_Empresa
{
    public partial class TelaCadProduto : Form
    {
        private ProdutoService _service = new ProdutoService();
        private string modo = "";
        public TelaCadProduto()
        {
            InitializeComponent();
            carregarDados();
        }

        private ProdutoService service = new ProdutoService();
        private void cadastrar()
        {
            if (!ValidarCampos())
            {
                return;
            }

            var produto = new Produto
            {
                Nome = txtNameProd.Text.Trim(),
                Tipo = txtType.Text.Trim(),
                Quantidade = int.Parse(txtAmount.Text.Trim()),
                Minimo = int.Parse(txtMinimum.Text.Trim()),
                Medida = txtMeasurements.Text.Trim(),
                Peso = txtWeight.Text.Trim(),
                Preco = decimal.Parse(txtPrice.Text.Trim()),
            };

            var (ok, erro) = service.Cadastrar(produto);

            if (ok)
            {
                MessageBox.Show("Cadastro Efetuado!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                carregarDados();
                LimparCampos();
            }
            else
            {
                MessageBox.Show(erro, "Aviso!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void atualizar()
        {
            if (!ValidarCampos())
            {
                return;
            }

            var produto = new Produto
            {
                Id = int.Parse(txtCodPro.Text.Trim()),
                Nome = txtNameProd.Text.Trim(),
                Tipo = txtType.Text.Trim(),
                Quantidade = int.Parse(txtAmount.Text.Trim()),
                Minimo = int.Parse(txtMinimum.Text.Trim()),
                Medida = txtMeasurements.Text.Trim(),
                Peso = txtWeight.Text.Trim(),
                Preco = decimal.Parse(txtPrice.Text.Trim()),
            };

            var (ok, erro) = _service.Atualizar(produto);

            if (ok)
            {
                MessageBox.Show("Dados atualizados com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                carregarDados();
                LimparCampos();
            }
            else
            {
                MessageBox.Show(erro, "Aviso!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void excluir()
        {
            var confirmar = MessageBox.Show(
                "Deseja realmente excluir este produto?",
                "Confirmar Exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmar != DialogResult.Yes) return;

            int id = int.Parse(txtCodPro.Text.Trim());
            var (ok, erro) = _service.Excluir(id);

            if (ok)
            {
                MessageBox.Show("Produto excluído com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                carregarDados();
                LimparCampos();
            }
            else
            {
                MessageBox.Show(erro, "Aviso!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void carregarDados()
        {
            dtgProdC.DataSource = service.ListarTodos();
        }

        private void buscarProduto()
        {
            dtgProdC.DataSource = service.BuscarPorNome(txtNameProd.Text.Trim());
        }

        private void listarInfo()
        {
            int id = int.Parse(txtCodPro.Text.Trim());
            var produto = _service.BuscarPorId(id);

            if (produto != null)
            {
                txtNameProd.Text = produto.Nome;
                txtType.Text = produto.Tipo;
                txtAmount.Text = produto.Quantidade.ToString();
                txtMinimum.Text = produto.Minimo.ToString();
                txtMeasurements.Text = produto.Medida;
                txtWeight.Text = produto.Peso;
                txtPrice.Text = produto.Preco.ToString();
            }
            else
            {
                MessageBox.Show("Produto não encontrado.", "Aviso!",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }


        private bool ValidarCampos()
        {
            bool valido = true;

            lblErroNome.Visible = false;
            lblErroTipo.Visible = false;
            lblErroQtd.Visible = false;
            lblErroMin.Visible = false;
            lblErroMed.Visible = false;
            lblErroPeso.Visible = false;
            lblErroPreco.Visible = false;

            if (txtNameProd.Text.Trim() == "")
            { lblErroNome.Text = "Campo obrigatório"; lblErroNome.ForeColor = Color.Red; lblErroNome.Visible = true; valido = false; }

            if (txtType.Text.Trim() == "")
            { lblErroTipo.Text = "Campo obrigatório"; lblErroTipo.ForeColor = Color.Red; lblErroTipo.Visible = true; valido = false; }

            if (txtAmount.Text.Trim() == "")
            { lblErroQtd.Text = "Campo obrigatório"; lblErroQtd.ForeColor = Color.Red; lblErroQtd.Visible = true; valido = false; }

            if (txtMinimum.Text.Trim() == "")
            { lblErroMin.Text = "Campo obrigatório"; lblErroMin.ForeColor = Color.Red; lblErroMin.Visible = true; valido = false; }

            if (txtMeasurements.Text.Trim() == "")
            { lblErroMed.Text = "Campo obrigatório"; lblErroMed.ForeColor = Color.Red; lblErroMed.Visible = true; valido = false; }

            if (txtWeight.Text.Trim() == "")
            { lblErroPeso.Text = "Campo obrigatório"; lblErroPeso.ForeColor = Color.Red; lblErroPeso.Visible = true; valido = false; }

            if (txtPrice.Text.Trim() == "")
            { lblErroPreco.Text = "Campo obrigatório"; lblErroPreco.ForeColor = Color.Red; lblErroPreco.Visible = true; valido = false; }

            return valido;
        }

        private void LimparCampos()
        {
            txtNameProd.Clear();
            txtType.Clear();
            txtAmount.Clear();
            txtMinimum.Clear();
            txtMeasurements.Clear();
            txtWeight.Clear();
            txtPrice.Clear();
        }

        private void btnHamProd_Click(object sender, EventArgs e)
        {
            pnlBarraLateral.Size = new Size(196, 518);
            dtgProdC.Size = new Size(996, 518);

            btnHamProd.Visible = false;
            btnHamProd.Enabled = false;

            lblTitle.Visible = true;
            lblTitle.Enabled = true;

            btnHamProd2.Enabled = true;
            btnHamProd2.Visible = true;

            btnCadPro.Enabled = true;
            btnCadPro.Visible = true;

            btnEdtPro.Enabled = true;
            btnEdtPro.Visible = true;

            btnDelPro.Enabled = true;
            btnDelPro.Visible = true;

            btnVoltar.Visible = true;
            btnVoltar.Enabled = true;
        }

        private void btnHamProd2_Click(object sender, EventArgs e)
        {

            pnlBarraLateral.Size = new Size(52, 518);
            dtgProdC.Size = new Size(1139, 518);

            btnHamProd2.Visible = false;
            btnHamProd2.Enabled = false;

            btnHamProd.Enabled = true;
            btnHamProd.Visible = true;

            lblTitle.Visible = false;
            lblTitle.Enabled = false;

            btnCadPro.Enabled = false;
            btnCadPro.Visible = false;

            btnEdtPro.Enabled = false;
            btnEdtPro.Visible = false;

            btnDelPro.Enabled = false;
            btnDelPro.Visible = false;

            btnVoltar.Visible = false;
            btnVoltar.Enabled = false;

            /*Desativação dos Títulos dos TextBox's*/
            lblNomeProd.Visible = false;
            lblNomeProd.Enabled = false;

            lblTipoProd.Visible = false;
            lblTipoProd.Enabled = false;

            lblQtdProd.Visible = false;
            lblQtdProd.Enabled = false;

            lblMinimoProd.Visible = false;
            lblMinimoProd.Enabled = false;

            lblMedPro.Visible = false;
            lblMedPro.Enabled = false;

            lblPesoPro.Visible = false;
            lblPesoPro.Enabled = false;

            lblPrecoPro.Visible = false;
            lblPrecoPro.Enabled = false;

            /*Desativação dos TextBox's*/

            txtCodPro.Visible = false;
            txtCodPro.Enabled = false;

            txtNameProd.Visible = false;
            txtNameProd.Enabled = false;

            txtType.Visible = false;
            txtType.Enabled = false;

            txtAmount.Visible = false;
            txtAmount.Enabled = false;

            txtMinimum.Visible = false;
            txtMinimum.Enabled = false;

            txtMeasurements.Visible = false;
            txtMeasurements.Enabled = false;

            txtWeight.Visible = false;
            txtWeight.Enabled = false;

            txtPrice.Visible = false;
            txtPrice.Enabled = false;

            /*Desativação do Botão*/

            btnConfirm.Visible = false;
            btnConfirm.Enabled = false;

            btnSearch.Visible = false;
            btnSearch.Enabled = false;
        }

        private void btnCadPro_Click(object sender, EventArgs e)
        {
            modo = "CADASTRO";
            btnConfirm.Text = "Cadastrar";

            lblTitle.Text = "";
            lblTitle.Visible = true;

            btnCadPro.Enabled = false;
            btnCadPro.Visible = false;

            btnEdtPro.Enabled = false;
            btnEdtPro.Visible = false;

            btnDelPro.Enabled = false;
            btnDelPro.Visible = false;

            txtCodPro.Visible = false;
            txtCodPro.Enabled = false;

            btnSearch.Visible = false;
            btnSearch.Enabled = false;

            btnVoltar.Visible = false;
            btnVoltar.Enabled = false;

            /*Ativação dos Títulos dos TextBox's*/
            lblNomeProd.Visible = true;
            lblNomeProd.Enabled = true;

            lblTipoProd.Visible = true;
            lblTipoProd.Enabled = true;

            lblQtdProd.Visible = true;
            lblQtdProd.Enabled = true;

            lblMinimoProd.Visible = true;
            lblMinimoProd.Enabled = true;

            lblMedPro.Visible = true;
            lblMedPro.Enabled = true;

            lblPesoPro.Visible = true;
            lblPesoPro.Enabled = true;

            lblPrecoPro.Visible = true;
            lblPrecoPro.Enabled = true;

            /*Ativação dos TextBox's*/

            txtNameProd.Visible = true;
            txtNameProd.Enabled = true;

            txtType.Visible = true;
            txtType.Enabled = true;

            txtAmount.Visible = true;
            txtAmount.Enabled = true;

            txtMinimum.Visible = true;
            txtMinimum.Enabled = true;

            txtMeasurements.Visible = true;
            txtMeasurements.Enabled = true;

            txtWeight.Visible = true;
            txtWeight.Enabled = true;

            txtPrice.Visible = true;
            txtPrice.Enabled = true;

            /*Desativação do Botão*/

            btnConfirm.Visible = true;
            btnConfirm.Enabled = true;


        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtCodPro.Text != String.Empty)
            {
                buscarProduto();
                listarInfo();

                /*Ativação dos Títulos dos TextBox's*/
                lblNomeProd.Visible = true;
                lblNomeProd.Enabled = true;

                lblTipoProd.Visible = true;
                lblTipoProd.Enabled = true;

                lblQtdProd.Visible = true;
                lblQtdProd.Enabled = true;

                lblMinimoProd.Visible = true;
                lblMinimoProd.Enabled = true;

                lblMedPro.Visible = true;
                lblMedPro.Enabled = true;

                lblPesoPro.Visible = true;
                lblPesoPro.Enabled = true;

                lblPrecoPro.Visible = true;
                lblPrecoPro.Enabled = true;

                /*Ativação dos TextBox's*/

                txtNameProd.Visible = true;
                txtNameProd.Enabled = true;

                txtType.Visible = true;
                txtType.Enabled = true;

                txtAmount.Visible = true;
                txtAmount.Enabled = false;

                txtMinimum.Visible = true;
                txtMinimum.Enabled = true;

                txtMeasurements.Visible = true;
                txtMeasurements.Enabled = true;

                txtWeight.Visible = true;
                txtWeight.Enabled = true;

                txtPrice.Visible = true;
                txtPrice.Enabled = true;

                /*Ativação do Botão*/

                btnConfirm.Visible = true;
                btnConfirm.Enabled = true;
            }

            else
            {
                MessageBox.Show("Preencha o campo de Código do Produto",
                    "Aviso!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (modo == "CADASTRO")
            {
                cadastrar();
            }
            else if (modo == "EDICAO")
            {
                atualizar();
            }

            else if (modo == "EXCLUSAO")
            {
                excluir();
            }
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
                e.KeyChar != (char)8)
            {
                e.Handled = true;
            }
        }

        private void txtMinimum_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMinimum_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
                e.KeyChar != (char)8)
            {
                e.Handled = true;
            }
        }

        private void btnEdtPro_Click(object sender, EventArgs e)
        {

            modo = "EDICAO";
            btnConfirm.Text = "Atualizar";

            lblTitle.Text = "";
            lblTitle.Visible = true;

            btnCadPro.Enabled = false;
            btnCadPro.Visible = false;

            btnEdtPro.Enabled = false;
            btnEdtPro.Visible = false;

            btnDelPro.Enabled = false;
            btnDelPro.Visible = false;

            txtCodPro.Visible = true;
            txtCodPro.Enabled = true;

            btnSearch.Visible = true;
            btnSearch.Enabled = true;

            btnVoltar.Visible = false;
            btnVoltar.Enabled = false;

            /*Desativação dos Títulos dos TextBox's*/
            lblNomeProd.Visible = false;
            lblNomeProd.Enabled = false;

            lblTipoProd.Visible = false;
            lblTipoProd.Enabled = false;

            lblQtdProd.Visible = false;
            lblQtdProd.Enabled = false;

            lblMinimoProd.Visible = false;
            lblMinimoProd.Enabled = false;

            lblMedPro.Visible = false;
            lblMedPro.Enabled = false;

            lblPesoPro.Visible = false;
            lblPesoPro.Enabled = false;

            lblPrecoPro.Visible = false;
            lblPrecoPro.Enabled = false;

            /*Desativação dos TextBox's*/

            txtNameProd.Visible = false;
            txtNameProd.Enabled = false;

            txtType.Visible = false;
            txtType.Enabled = false;

            txtAmount.Visible = false;
            txtAmount.Enabled = false;

            txtMinimum.Visible = false;
            txtMinimum.Enabled = false;

            txtMeasurements.Visible = false;
            txtMeasurements.Enabled = false;

            txtWeight.Visible = false;
            txtWeight.Enabled = false;

            txtPrice.Visible = false;
            txtPrice.Enabled = false;

            /*Desativação do Botão*/

            btnConfirm.Visible = false;
            btnConfirm.Enabled = false;
        }

        private void txtCodPro_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
                e.KeyChar != (char)8)
            {
                e.Handled = true;
            }
        }

        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
                e.KeyChar != (char)8 &&
                e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }

        private void btnDelPro_Click(object sender, EventArgs e)
        {
            modo = "EXCLUSAO";
            btnConfirm.Text = "Excluir";

            lblTitle.Text = "";
            lblTitle.Visible = true;

            btnCadPro.Enabled = false;
            btnCadPro.Visible = false;

            btnEdtPro.Enabled = false;
            btnEdtPro.Visible = false;

            btnDelPro.Enabled = false;
            btnDelPro.Visible = false;

            txtCodPro.Visible = true;
            txtCodPro.Enabled = true;

            btnSearch.Visible = false;
            btnSearch.Enabled = false;

            btnVoltar.Visible = false;
            btnVoltar.Enabled = false;

            /*Desativação dos Títulos dos TextBox's*/
            lblNomeProd.Visible = false;
            lblNomeProd.Enabled = false;

            lblTipoProd.Visible = false;
            lblTipoProd.Enabled = false;

            lblQtdProd.Visible = false;
            lblQtdProd.Enabled = false;

            lblMinimoProd.Visible = false;
            lblMinimoProd.Enabled = false;

            lblMedPro.Visible = false;
            lblMedPro.Enabled = false;

            lblPesoPro.Visible = false;
            lblPesoPro.Enabled = false;

            lblPrecoPro.Visible = false;
            lblPrecoPro.Enabled = false;

            /*Desativação dos TextBox's*/

            txtNameProd.Visible = false;
            txtNameProd.Enabled = false;

            txtType.Visible = false;
            txtType.Enabled = false;

            txtAmount.Visible = false;
            txtAmount.Enabled = false;

            txtMinimum.Visible = false;
            txtMinimum.Enabled = false;

            txtMeasurements.Visible = false;
            txtMeasurements.Enabled = false;

            txtWeight.Visible = false;
            txtWeight.Enabled = false;

            txtPrice.Visible = false;
            txtPrice.Enabled = false;

            /*Desativação do Botão*/

            btnConfirm.Visible = true;
            btnConfirm.Enabled = true;
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            var ini = new TelaInicio();
            ini.Show();
            this.Close();
        }
    }
}

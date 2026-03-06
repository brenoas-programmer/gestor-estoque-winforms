using Aula;
using Gestao_Empresa.Models;
using Gestao_Empresa.Services;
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

namespace Gestao_Empresa
{
    public partial class TelaGestao : Form
    {
        private ProdutoService produtoService = new ProdutoService();
        private MovimentacaoService movimentacaoService = new MovimentacaoService();
        public TelaGestao()
        {
            InitializeComponent();
            carregarDados();
            abaixoMinimo();
            timerAviso.Interval = 500;
            timerAviso.Start();
        }

        private void carregarDados()
        {
            dtgGProd.DataSource = produtoService.ListarTodos();
        }

        private void abaixoMinimo()
        {
            dtgAviso.DataSource = produtoService.ListarAbaixoDoMinimo();
        }

        private void buscarId()
        {
            int id = int.Parse(txtCod.Text.Trim());
            var produto = produtoService.BuscarPorId(id);

            if (produto != null)
            {
                txtQtdAtual.Text = produto.Quantidade.ToString();
            }
                
            else
            {
                MessageBox.Show("Produto não encontrado.", "Aviso!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
                
        }

        private void buscarNome()
        {
            dtgGProd.DataSource = produtoService.BuscarPorNome(txtNomeProd.Text.Trim());
        }

        private void registrarMovimentacao()
        {
            if (txtCod.Text == string.Empty || txtEditQtd.Text == string.Empty || txtQtdAtual.Text == string.Empty)
            {
                MessageBox.Show("Preencha todos os campos antes de confirmar.", "Aviso!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (!rdbEntrada.Checked && !rdbSaida.Checked)
            {
                MessageBox.Show("Selecione Entrada ou Saída.", "Aviso!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            var mov = new Movimentacao
            {
                IdProduto = int.Parse(txtCod.Text.Trim()),
                IdUsuario = User.idU,
                Tipo = rdbEntrada.Checked ? "Entrada" : "Saida",
                Quantidade = int.Parse(txtEditQtd.Text.Trim()),
                QuantidadeAnterior = int.Parse(txtQtdAtual.Text.Trim()),
            };

            var (ok, erro) = movimentacaoService.Registrar(mov);

            if (ok)
            {
                MessageBox.Show("Movimentação registrada com sucesso!");
                LimparCampos();
            }
            else
            {
                MessageBox.Show(erro, "Aviso!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void LimparCampos()
        {
            txtQtdAtual.Clear();
            txtEditQtd.Clear();
            txtCod.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            registrarMovimentacao();
            carregarDados();
            abaixoMinimo();
        }

        private void btnSearchName_Click(object sender, EventArgs e)
        {
            buscarNome();
        }

        private void btnSearchCod_Click(object sender, EventArgs e)
        {
            buscarId();
        }

        private void btnVoltarInicio_Click(object sender, EventArgs e)
        {
            var init = new TelaInicio();
            init.Show();
            this.Close();
        }

        private void timerAviso_Tick(object sender, EventArgs e)
        {
            lblAviso.Visible = !lblAviso.Visible;
        }

        private void dtgAviso_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnConfirmarMov_Click(object sender, EventArgs e)
        {
            registrarMovimentacao();
            carregarDados();
            abaixoMinimo();
        }
    }
}

namespace Gestao_Empresa
{
    partial class TelaGestao
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TelaGestao));
            pnlBarraLateral = new Panel();
            btnConfirmarMov = new Button();
            panel1 = new Panel();
            btnSearchCod = new Button();
            btnSearchName = new Button();
            btnVoltarInicio = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtEditQtd = new TextBox();
            txtQtdAtual = new TextBox();
            rdbSaida = new RadioButton();
            rdbEntrada = new RadioButton();
            txtCod = new TextBox();
            txtNomeProd = new TextBox();
            dtgGProd = new DataGridView();
            dtgAviso = new DataGridView();
            panel2 = new Panel();
            lblAviso = new Label();
            timerAviso = new System.Windows.Forms.Timer(components);
            pnlBarraLateral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgGProd).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtgAviso).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBarraLateral
            // 
            pnlBarraLateral.BackColor = Color.MidnightBlue;
            pnlBarraLateral.Controls.Add(btnConfirmarMov);
            pnlBarraLateral.Controls.Add(panel1);
            pnlBarraLateral.Controls.Add(btnSearchCod);
            pnlBarraLateral.Controls.Add(btnSearchName);
            pnlBarraLateral.Controls.Add(btnVoltarInicio);
            pnlBarraLateral.Controls.Add(label4);
            pnlBarraLateral.Controls.Add(label3);
            pnlBarraLateral.Controls.Add(label2);
            pnlBarraLateral.Controls.Add(label1);
            pnlBarraLateral.Controls.Add(txtEditQtd);
            pnlBarraLateral.Controls.Add(txtQtdAtual);
            pnlBarraLateral.Controls.Add(rdbSaida);
            pnlBarraLateral.Controls.Add(rdbEntrada);
            pnlBarraLateral.Controls.Add(txtCod);
            pnlBarraLateral.Controls.Add(txtNomeProd);
            pnlBarraLateral.Dock = DockStyle.Left;
            pnlBarraLateral.ForeColor = Color.White;
            pnlBarraLateral.Location = new Point(0, 0);
            pnlBarraLateral.Name = "pnlBarraLateral";
            pnlBarraLateral.Size = new Size(185, 624);
            pnlBarraLateral.TabIndex = 0;
            // 
            // btnConfirmarMov
            // 
            btnConfirmarMov.BackColor = Color.SeaGreen;
            btnConfirmarMov.FlatAppearance.BorderSize = 0;
            btnConfirmarMov.FlatStyle = FlatStyle.Flat;
            btnConfirmarMov.Location = new Point(21, 419);
            btnConfirmarMov.Name = "btnConfirmarMov";
            btnConfirmarMov.Size = new Size(139, 39);
            btnConfirmarMov.TabIndex = 15;
            btnConfirmarMov.Text = "CONFIRMAR";
            btnConfirmarMov.UseVisualStyleBackColor = false;
            btnConfirmarMov.Click += btnConfirmarMov_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Location = new Point(-2, 109);
            panel1.Name = "panel1";
            panel1.Size = new Size(185, 1);
            panel1.TabIndex = 14;
            // 
            // btnSearchCod
            // 
            btnSearchCod.BackgroundImage = (Image)resources.GetObject("btnSearchCod.BackgroundImage");
            btnSearchCod.BackgroundImageLayout = ImageLayout.None;
            btnSearchCod.FlatAppearance.BorderSize = 0;
            btnSearchCod.FlatStyle = FlatStyle.Flat;
            btnSearchCod.Location = new Point(136, 138);
            btnSearchCod.Name = "btnSearchCod";
            btnSearchCod.Size = new Size(45, 24);
            btnSearchCod.TabIndex = 13;
            btnSearchCod.UseVisualStyleBackColor = true;
            btnSearchCod.Click += btnSearchCod_Click;
            // 
            // btnSearchName
            // 
            btnSearchName.BackgroundImage = (Image)resources.GetObject("btnSearchName.BackgroundImage");
            btnSearchName.BackgroundImageLayout = ImageLayout.None;
            btnSearchName.FlatAppearance.BorderSize = 0;
            btnSearchName.FlatStyle = FlatStyle.Flat;
            btnSearchName.Location = new Point(136, 75);
            btnSearchName.Name = "btnSearchName";
            btnSearchName.Size = new Size(45, 23);
            btnSearchName.TabIndex = 12;
            btnSearchName.UseVisualStyleBackColor = true;
            btnSearchName.Click += btnSearchName_Click;
            // 
            // btnVoltarInicio
            // 
            btnVoltarInicio.BackgroundImage = (Image)resources.GetObject("btnVoltarInicio.BackgroundImage");
            btnVoltarInicio.BackgroundImageLayout = ImageLayout.None;
            btnVoltarInicio.FlatAppearance.BorderSize = 0;
            btnVoltarInicio.FlatStyle = FlatStyle.Flat;
            btnVoltarInicio.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVoltarInicio.Location = new Point(108, 12);
            btnVoltarInicio.Name = "btnVoltarInicio";
            btnVoltarInicio.Size = new Size(93, 25);
            btnVoltarInicio.TabIndex = 11;
            btnVoltarInicio.Text = "VOLTAR";
            btnVoltarInicio.UseVisualStyleBackColor = true;
            btnVoltarInicio.Click += btnVoltarInicio_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(0, 321);
            label4.Name = "label4";
            label4.Size = new Size(190, 15);
            label4.TabIndex = 10;
            label4.Text = "QUANTIDADE DE MOVIMENTADA:\r\n";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(21, 268);
            label3.Name = "label3";
            label3.Size = new Size(123, 15);
            label3.TabIndex = 9;
            label3.Text = "QUANTIDADE ATUAL:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(21, 120);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 8;
            label2.Text = "CODIGO:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(21, 57);
            label1.Name = "label1";
            label1.Size = new Size(45, 15);
            label1.TabIndex = 7;
            label1.Text = "NOME:";
            // 
            // txtEditQtd
            // 
            txtEditQtd.Location = new Point(21, 349);
            txtEditQtd.Name = "txtEditQtd";
            txtEditQtd.PlaceholderText = "Digite a nova quatidade";
            txtEditQtd.Size = new Size(148, 23);
            txtEditQtd.TabIndex = 5;
            // 
            // txtQtdAtual
            // 
            txtQtdAtual.Enabled = false;
            txtQtdAtual.Location = new Point(21, 286);
            txtQtdAtual.Name = "txtQtdAtual";
            txtQtdAtual.Size = new Size(148, 23);
            txtQtdAtual.TabIndex = 4;
            // 
            // rdbSaida
            // 
            rdbSaida.AutoSize = true;
            rdbSaida.ForeColor = Color.White;
            rdbSaida.Location = new Point(21, 229);
            rdbSaida.Name = "rdbSaida";
            rdbSaida.Size = new Size(132, 19);
            rdbSaida.TabIndex = 3;
            rdbSaida.TabStop = true;
            rdbSaida.Text = "SAÍDA DE PRODUTO";
            rdbSaida.UseVisualStyleBackColor = true;
            // 
            // rdbEntrada
            // 
            rdbEntrada.AutoSize = true;
            rdbEntrada.ForeColor = Color.White;
            rdbEntrada.Location = new Point(21, 184);
            rdbEntrada.Name = "rdbEntrada";
            rdbEntrada.Size = new Size(152, 19);
            rdbEntrada.TabIndex = 2;
            rdbEntrada.TabStop = true;
            rdbEntrada.Text = "ENTRADA DE PRODUTO";
            rdbEntrada.UseVisualStyleBackColor = true;
            // 
            // txtCod
            // 
            txtCod.Location = new Point(21, 138);
            txtCod.Name = "txtCod";
            txtCod.PlaceholderText = "Insira o codigo";
            txtCod.Size = new Size(109, 23);
            txtCod.TabIndex = 1;
            // 
            // txtNomeProd
            // 
            txtNomeProd.Location = new Point(21, 75);
            txtNomeProd.Name = "txtNomeProd";
            txtNomeProd.PlaceholderText = "Buscar por Nome";
            txtNomeProd.Size = new Size(109, 23);
            txtNomeProd.TabIndex = 0;
            // 
            // dtgGProd
            // 
            dtgGProd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dtgGProd.BackgroundColor = SystemColors.Window;
            dtgGProd.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgGProd.Dock = DockStyle.Top;
            dtgGProd.GridColor = Color.Black;
            dtgGProd.Location = new Point(185, 0);
            dtgGProd.Name = "dtgGProd";
            dtgGProd.Size = new Size(880, 283);
            dtgGProd.TabIndex = 1;
            // 
            // dtgAviso
            // 
            dtgAviso.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dtgAviso.BackgroundColor = SystemColors.Window;
            dtgAviso.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgAviso.Dock = DockStyle.Bottom;
            dtgAviso.GridColor = Color.Black;
            dtgAviso.Location = new Point(185, 316);
            dtgAviso.Name = "dtgAviso";
            dtgAviso.Size = new Size(880, 308);
            dtgAviso.TabIndex = 2;
            dtgAviso.CellContentClick += dtgAviso_CellContentClick;
            // 
            // panel2
            // 
            panel2.BackColor = Color.MidnightBlue;
            panel2.Controls.Add(lblAviso);
            panel2.Location = new Point(185, 283);
            panel2.Name = "panel2";
            panel2.Size = new Size(880, 35);
            panel2.TabIndex = 3;
            // 
            // lblAviso
            // 
            lblAviso.AutoSize = true;
            lblAviso.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAviso.ForeColor = Color.Red;
            lblAviso.Location = new Point(37, 5);
            lblAviso.Name = "lblAviso";
            lblAviso.Size = new Size(821, 21);
            lblAviso.TabIndex = 0;
            lblAviso.Text = "ATENÇÃO OS PRODUTOS LISTADOS ABAIXO ESTÃO COM A QUANTIDADE EM ESTOQUE ABAIXO DO MINIMO";
            // 
            // timerAviso
            // 
            timerAviso.Tick += timerAviso_Tick;
            // 
            // TelaGestao
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1065, 624);
            Controls.Add(panel2);
            Controls.Add(dtgAviso);
            Controls.Add(dtgGProd);
            Controls.Add(pnlBarraLateral);
            Name = "TelaGestao";
            Text = "TelaGestao";
            pnlBarraLateral.ResumeLayout(false);
            pnlBarraLateral.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtgGProd).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtgAviso).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBarraLateral;
        private RadioButton rdbEntrada;
        private TextBox txtCod;
        private TextBox txtNomeProd;
        private TextBox txtEditQtd;
        private TextBox txtQtdAtual;
        private RadioButton rdbSaida;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnVoltarInicio;
        private DataGridView dtgGProd;
        private Button btnSearchCod;
        private Button btnSearchName;
        private Panel panel1;
        private DataGridView dtgAviso;
        private Panel panel2;
        private Label lblAviso;
        private System.Windows.Forms.Timer timerAviso;
        private Button btnConfirmarMov;
    }
}
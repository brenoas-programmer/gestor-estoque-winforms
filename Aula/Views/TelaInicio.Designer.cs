namespace Aula
{
    partial class TelaInicio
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TelaInicio));
            pnlBarraLateral = new Panel();
            btnAlt = new Button();
            btnHam2 = new Button();
            btnLogout = new Button();
            btnEstoque = new Button();
            btnCadTool = new Button();
            btnHam = new Button();
            dtgProdutos = new DataGridView();
            pnlBarraLateral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgProdutos).BeginInit();
            SuspendLayout();
            // 
            // pnlBarraLateral
            // 
            pnlBarraLateral.BackColor = Color.MidnightBlue;
            pnlBarraLateral.Controls.Add(btnAlt);
            pnlBarraLateral.Controls.Add(btnHam2);
            pnlBarraLateral.Controls.Add(btnLogout);
            pnlBarraLateral.Controls.Add(btnEstoque);
            pnlBarraLateral.Controls.Add(btnCadTool);
            pnlBarraLateral.Controls.Add(btnHam);
            pnlBarraLateral.Dock = DockStyle.Left;
            pnlBarraLateral.Location = new Point(0, 0);
            pnlBarraLateral.Name = "pnlBarraLateral";
            pnlBarraLateral.Size = new Size(50, 507);
            pnlBarraLateral.TabIndex = 1;
            // 
            // btnAlt
            // 
            btnAlt.BackgroundImage = (Image)resources.GetObject("btnAlt.BackgroundImage");
            btnAlt.BackgroundImageLayout = ImageLayout.None;
            btnAlt.Enabled = false;
            btnAlt.FlatAppearance.BorderSize = 0;
            btnAlt.FlatStyle = FlatStyle.Flat;
            btnAlt.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAlt.ForeColor = Color.White;
            btnAlt.Location = new Point(3, 338);
            btnAlt.Name = "btnAlt";
            btnAlt.Size = new Size(139, 43);
            btnAlt.TabIndex = 4;
            btnAlt.Text = "        ALTERACOES";
            btnAlt.UseVisualStyleBackColor = true;
            btnAlt.Visible = false;
            btnAlt.Click += btnAlt_Click;
            // 
            // btnHam2
            // 
            btnHam2.BackColor = Color.MidnightBlue;
            btnHam2.BackgroundImage = (Image)resources.GetObject("btnHam2.BackgroundImage");
            btnHam2.FlatAppearance.BorderSize = 0;
            btnHam2.FlatStyle = FlatStyle.Flat;
            btnHam2.Location = new Point(84, 7);
            btnHam2.Name = "btnHam2";
            btnHam2.Size = new Size(40, 39);
            btnHam2.TabIndex = 3;
            btnHam2.UseVisualStyleBackColor = false;
            btnHam2.Visible = false;
            btnHam2.Click += btnHam2_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackgroundImage = (Image)resources.GetObject("btnLogout.BackgroundImage");
            btnLogout.BackgroundImageLayout = ImageLayout.None;
            btnLogout.Enabled = false;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(0, 455);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(142, 42);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "SAIR";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Visible = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnEstoque
            // 
            btnEstoque.BackgroundImage = (Image)resources.GetObject("btnEstoque.BackgroundImage");
            btnEstoque.BackgroundImageLayout = ImageLayout.None;
            btnEstoque.Enabled = false;
            btnEstoque.FlatAppearance.BorderSize = 0;
            btnEstoque.FlatStyle = FlatStyle.Flat;
            btnEstoque.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEstoque.ForeColor = Color.White;
            btnEstoque.Location = new Point(0, 248);
            btnEstoque.Name = "btnEstoque";
            btnEstoque.Size = new Size(154, 52);
            btnEstoque.TabIndex = 3;
            btnEstoque.Text = "CONTROLE \r\nESTOQUE";
            btnEstoque.UseVisualStyleBackColor = true;
            btnEstoque.Visible = false;
            btnEstoque.Click += btnEstoque_Click;
            // 
            // btnCadTool
            // 
            btnCadTool.BackgroundImage = (Image)resources.GetObject("btnCadTool.BackgroundImage");
            btnCadTool.BackgroundImageLayout = ImageLayout.None;
            btnCadTool.Enabled = false;
            btnCadTool.FlatAppearance.BorderSize = 0;
            btnCadTool.FlatStyle = FlatStyle.Flat;
            btnCadTool.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCadTool.ForeColor = Color.White;
            btnCadTool.Location = new Point(0, 154);
            btnCadTool.Name = "btnCadTool";
            btnCadTool.Size = new Size(154, 52);
            btnCadTool.TabIndex = 2;
            btnCadTool.Text = "CADASTRAR \r\nMATERIAIS";
            btnCadTool.UseVisualStyleBackColor = true;
            btnCadTool.Visible = false;
            btnCadTool.Click += btnCadTool_Click;
            // 
            // btnHam
            // 
            btnHam.BackgroundImage = (Image)resources.GetObject("btnHam.BackgroundImage");
            btnHam.FlatAppearance.BorderSize = 0;
            btnHam.FlatStyle = FlatStyle.Flat;
            btnHam.Location = new Point(5, 7);
            btnHam.Name = "btnHam";
            btnHam.Size = new Size(43, 39);
            btnHam.TabIndex = 0;
            btnHam.UseVisualStyleBackColor = true;
            btnHam.Click += btnHam_Click;
            // 
            // dtgProdutos
            // 
            dtgProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dtgProdutos.BackgroundColor = Color.White;
            dtgProdutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgProdutos.Dock = DockStyle.Right;
            dtgProdutos.GridColor = Color.Black;
            dtgProdutos.Location = new Point(45, 0);
            dtgProdutos.Name = "dtgProdutos";
            dtgProdutos.Size = new Size(939, 507);
            dtgProdutos.TabIndex = 4;
            // 
            // TelaInicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            ClientSize = new Size(984, 507);
            Controls.Add(pnlBarraLateral);
            Controls.Add(dtgProdutos);
            Name = "TelaInicio";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TelaInicio";
            pnlBarraLateral.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtgProdutos).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel pnlBarraLateral;
        private Button btnHam;
        private Button btnHam2;
        private Button btnEstoque;
        private Button btnCadTool;
        private Button btnLogout;
        private DataGridView dtgProdutos;
        private Button btnAlt;
    }
}
namespace Gestao_Empresa
{
    partial class TelaAlteracoes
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            dtgAlt = new DataGridView();
            btnVoltar = new Button();
            btnBuscar = new Button();
            txtNameAlt = new TextBox();
            label1 = new Label();
            panelBusca = new Panel();
            ((System.ComponentModel.ISupportInitialize)dtgAlt).BeginInit();
            panelBusca.SuspendLayout();
            SuspendLayout();
            // 
            // dtgAlt
            // 
            dtgAlt.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgAlt.BackgroundColor = Color.White;
            dtgAlt.BorderStyle = BorderStyle.None;
            dtgAlt.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(250, 250, 250);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(100, 100, 100);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(250, 250, 250);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dtgAlt.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dtgAlt.ColumnHeadersHeight = 45;
            dtgAlt.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(235, 245, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(0, 120, 215);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dtgAlt.DefaultCellStyle = dataGridViewCellStyle2;
            dtgAlt.Dock = DockStyle.Fill;
            dtgAlt.EnableHeadersVisualStyles = false;
            dtgAlt.GridColor = Color.FromArgb(235, 235, 235);
            dtgAlt.Location = new Point(0, 70);
            dtgAlt.Name = "dtgAlt";
            dtgAlt.RowHeadersVisible = false;
            dtgAlt.RowTemplate.Height = 40;
            dtgAlt.Size = new Size(1146, 530);
            dtgAlt.TabIndex = 0;
            // 
            // btnVoltar
            // 
            btnVoltar.Cursor = Cursors.Hand;
            btnVoltar.FlatAppearance.BorderSize = 0;
            btnVoltar.FlatStyle = FlatStyle.Flat;
            btnVoltar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVoltar.ForeColor = Color.White;
            btnVoltar.Location = new Point(1052, 22);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(140, 30);
            btnVoltar.TabIndex = 0;
            btnVoltar.Text = "← VOLTAR";
            btnVoltar.TextAlign = ContentAlignment.MiddleLeft;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(0, 122, 204);
            btnBuscar.Cursor = Cursors.Hand;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(340, 20);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(100, 32);
            btnBuscar.TabIndex = 0;
            btnBuscar.Text = "BUSCAR";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // txtNameAlt
            // 
            txtNameAlt.BorderStyle = BorderStyle.FixedSingle;
            txtNameAlt.Font = new Font("Segoe UI", 11F);
            txtNameAlt.Location = new Point(70, 22);
            txtNameAlt.Name = "txtNameAlt";
            txtNameAlt.PlaceholderText = "Nome do Usuário";
            txtNameAlt.Size = new Size(250, 27);
            txtNameAlt.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(20, 25);
            label1.Name = "label1";
            label1.Size = new Size(44, 13);
            label1.TabIndex = 2;
            label1.Text = "NOME:";
            // 
            // panelBusca
            // 
            panelBusca.BackColor = Color.MidnightBlue;
            panelBusca.Controls.Add(btnVoltar);
            panelBusca.Controls.Add(btnBuscar);
            panelBusca.Controls.Add(txtNameAlt);
            panelBusca.Controls.Add(label1);
            panelBusca.Dock = DockStyle.Top;
            panelBusca.Location = new Point(0, 0);
            panelBusca.Name = "panelBusca";
            panelBusca.Padding = new Padding(20, 10, 20, 10);
            panelBusca.Size = new Size(1146, 70);
            panelBusca.TabIndex = 2;
            // 
            // TelaAlteracoes
            // 
            BackColor = Color.FromArgb(245, 247, 251);
            ClientSize = new Size(1146, 600);
            Controls.Add(dtgAlt);
            Controls.Add(panelBusca);
            FormBorderStyle = FormBorderStyle.None;
            Name = "TelaAlteracoes";
            ((System.ComponentModel.ISupportInitialize)dtgAlt).EndInit();
            panelBusca.ResumeLayout(false);
            panelBusca.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dtgAlt;
        private Button btnVoltar;
        // Adicionando o novo Painel
        private Panel panelBusca;
        // Movendo estes para o panelBusca
        private Label label1;
        private TextBox txtNameAlt;
        private Button btnBuscar;
    }
}
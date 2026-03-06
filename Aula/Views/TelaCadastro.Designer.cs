namespace Aula
{
    partial class TelaCadastro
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtUser = new TextBox();
            txtCreateL = new TextBox();
            txtCreateS = new TextBox();
            chkMostrarSe = new CheckBox();
            btnCadastrar = new Button();
            linkLabel1 = new LinkLabel();
            lblErroUser = new Label();
            lblErroLo = new Label();
            lblErroSe = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(55, 115);
            label1.Name = "label1";
            label1.Size = new Size(120, 15);
            label1.TabIndex = 1;
            label1.Text = "NOME DE USUÁRIO:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(55, 200);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 3;
            label2.Text = "LOGIN ID:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(55, 285);
            label3.Name = "label3";
            label3.Size = new Size(49, 15);
            label3.TabIndex = 5;
            label3.Text = "SENHA:";
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(45, 55, 72);
            label4.Location = new Point(50, 45);
            label4.Name = "label4";
            label4.Size = new Size(300, 40);
            label4.TabIndex = 0;
            label4.Text = "CRIAR CONTA";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtUser
            // 
            txtUser.BorderStyle = BorderStyle.FixedSingle;
            txtUser.Font = new Font("Segoe UI", 12F);
            txtUser.Location = new Point(55, 140);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(290, 29);
            txtUser.TabIndex = 2;
            // 
            // txtCreateL
            // 
            txtCreateL.BorderStyle = BorderStyle.FixedSingle;
            txtCreateL.Font = new Font("Segoe UI", 12F);
            txtCreateL.Location = new Point(55, 225);
            txtCreateL.Name = "txtCreateL";
            txtCreateL.Size = new Size(290, 29);
            txtCreateL.TabIndex = 4;
            // 
            // txtCreateS
            // 
            txtCreateS.BorderStyle = BorderStyle.FixedSingle;
            txtCreateS.Font = new Font("Segoe UI", 12F);
            txtCreateS.Location = new Point(55, 310);
            txtCreateS.Name = "txtCreateS";
            txtCreateS.Size = new Size(290, 29);
            txtCreateS.TabIndex = 6;
            txtCreateS.UseSystemPasswordChar = true;
            // 
            // chkMostrarSe
            // 
            chkMostrarSe.FlatStyle = FlatStyle.Flat;
            chkMostrarSe.Font = new Font("Segoe UI", 9F);
            chkMostrarSe.Location = new Point(55, 355);
            chkMostrarSe.Name = "chkMostrarSe";
            chkMostrarSe.Size = new Size(120, 20);
            chkMostrarSe.TabIndex = 7;
            chkMostrarSe.Text = "Mostrar Senha";
            chkMostrarSe.CheckedChanged += chkMostrarSe_CheckedChanged_1;
            // 
            // btnCadastrar
            // 
            btnCadastrar.BackColor = Color.FromArgb(0, 51, 204);
            btnCadastrar.Cursor = Cursors.Hand;
            btnCadastrar.FlatAppearance.BorderSize = 0;
            btnCadastrar.FlatStyle = FlatStyle.Flat;
            btnCadastrar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCadastrar.ForeColor = Color.White;
            btnCadastrar.Location = new Point(55, 410);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(290, 50);
            btnCadastrar.TabIndex = 8;
            btnCadastrar.Text = "CONFIRMAR";
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += btnCadastrar_Click_1;
            // 
            // linkLabel1
            // 
            linkLabel1.Font = new Font("Segoe UI", 10F);
            linkLabel1.LinkColor = Color.FromArgb(0, 51, 204);
            linkLabel1.Location = new Point(50, 490);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(300, 20);
            linkLabel1.TabIndex = 9;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Já tem uma conta?";
            linkLabel1.TextAlign = ContentAlignment.MiddleCenter;
            linkLabel1.LinkClicked += linkLabel1_LinkClicked_1;
            // 
            // lblErroUser
            // 
            lblErroUser.Location = new Point(0, 0);
            lblErroUser.Name = "lblErroUser";
            lblErroUser.Size = new Size(100, 23);
            lblErroUser.TabIndex = 10;
            // 
            // lblErroLo
            // 
            lblErroLo.Location = new Point(0, 0);
            lblErroLo.Name = "lblErroLo";
            lblErroLo.Size = new Size(100, 23);
            lblErroLo.TabIndex = 11;
            // 
            // lblErroSe
            // 
            lblErroSe.Location = new Point(0, 0);
            lblErroSe.Name = "lblErroSe";
            lblErroSe.Size = new Size(100, 23);
            lblErroSe.TabIndex = 12;
            // 
            // TelaCadastro
            // 
            BackColor = Color.FromArgb(210, 232, 248);
            ClientSize = new Size(400, 543);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(txtUser);
            Controls.Add(label2);
            Controls.Add(txtCreateL);
            Controls.Add(label3);
            Controls.Add(txtCreateS);
            Controls.Add(chkMostrarSe);
            Controls.Add(btnCadastrar);
            Controls.Add(linkLabel1);
            Controls.Add(lblErroUser);
            Controls.Add(lblErroLo);
            Controls.Add(lblErroSe);
            FormBorderStyle = FormBorderStyle.None;
            Name = "TelaCadastro";
            StartPosition = FormStartPosition.CenterScreen;
            ResumeLayout(false);
            PerformLayout();
        }

        private void ConfigurarErro(Label lbl, int y)
        {
            lbl.ForeColor = Color.Red;
            lbl.Font = new Font("Segoe UI", 7F);
            lbl.Location = new Point(175, y);
            lbl.AutoSize = true;
            lbl.Text = "";
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtUser;
        private TextBox txtCreateL;
        private TextBox txtCreateS;
        private CheckBox chkMostrarSe;
        private Button btnCadastrar;
        private LinkLabel linkLabel1;
        private Label lblErroUser;
        private Label lblErroLo;
        private Label lblErroSe;
        private Label label4;
    }
}
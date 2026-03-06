namespace Aula
{
    partial class TelaLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtLogin = new TextBox();
            txtSenha = new TextBox();
            chkMostrar = new CheckBox();
            btnLogar = new Button();
            lklCriarC = new LinkLabel();
            lblErroLo = new Label();
            lblErroSe = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(60, 130);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 1;
            label1.Text = "LOGIN:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(60, 220);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 3;
            label2.Text = "SENHA:";
            // 
            // txtLogin
            // 
            txtLogin.BorderStyle = BorderStyle.FixedSingle;
            txtLogin.Font = new Font("Segoe UI", 12F);
            txtLogin.Location = new Point(60, 155);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(280, 29);
            txtLogin.TabIndex = 2;
            // 
            // txtSenha
            // 
            txtSenha.BorderStyle = BorderStyle.FixedSingle;
            txtSenha.Font = new Font("Segoe UI", 12F);
            txtSenha.Location = new Point(60, 245);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(280, 29);
            txtSenha.TabIndex = 4;
            txtSenha.UseSystemPasswordChar = true;
            // 
            // chkMostrar
            // 
            chkMostrar.FlatStyle = FlatStyle.Flat;
            chkMostrar.Font = new Font("Segoe UI", 9F);
            chkMostrar.Location = new Point(60, 285);
            chkMostrar.Name = "chkMostrar";
            chkMostrar.Size = new Size(150, 20);
            chkMostrar.TabIndex = 5;
            chkMostrar.Text = "Mostrar Senha";
            chkMostrar.CheckedChanged += chkMostrar_CheckedChanged_1;
            // 
            // btnLogar
            // 
            btnLogar.BackColor = Color.FromArgb(0, 51, 204);
            btnLogar.Cursor = Cursors.Hand;
            btnLogar.FlatAppearance.BorderSize = 0;
            btnLogar.FlatStyle = FlatStyle.Flat;
            btnLogar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLogar.ForeColor = Color.White;
            btnLogar.Location = new Point(60, 340);
            btnLogar.Name = "btnLogar";
            btnLogar.Size = new Size(280, 50);
            btnLogar.TabIndex = 6;
            btnLogar.Text = "Entrar";
            btnLogar.UseVisualStyleBackColor = false;
            btnLogar.Click += btnLogar_Click_1;
            // 
            // lklCriarC
            // 
            lklCriarC.Font = new Font("Segoe UI", 10F);
            lklCriarC.LinkColor = Color.FromArgb(0, 51, 204);
            lklCriarC.Location = new Point(50, 420);
            lklCriarC.Name = "lklCriarC";
            lklCriarC.Size = new Size(300, 20);
            lklCriarC.TabIndex = 7;
            lklCriarC.TabStop = true;
            lklCriarC.Text = "Criar uma conta";
            lklCriarC.TextAlign = ContentAlignment.MiddleCenter;
            lklCriarC.LinkClicked += lklCriarC_LinkClicked_1;
            // 
            // lblErroLo
            // 
            lblErroLo.AutoSize = true;
            lblErroLo.Font = new Font("Segoe UI", 8F);
            lblErroLo.ForeColor = Color.Red;
            lblErroLo.Location = new Point(110, 131);
            lblErroLo.Name = "lblErroLo";
            lblErroLo.Size = new Size(0, 13);
            lblErroLo.TabIndex = 8;
            // 
            // lblErroSe
            // 
            lblErroSe.AutoSize = true;
            lblErroSe.Font = new Font("Segoe UI", 8F);
            lblErroSe.ForeColor = Color.Red;
            lblErroSe.Location = new Point(110, 221);
            lblErroSe.Name = "lblErroSe";
            lblErroSe.Size = new Size(0, 13);
            lblErroSe.TabIndex = 9;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(45, 55, 72);
            label3.Location = new Point(50, 60);
            label3.Name = "label3";
            label3.Size = new Size(300, 40);
            label3.TabIndex = 0;
            label3.Text = "WELCOME TO SYSTEMS";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // TelaLogin
            // 
            BackColor = Color.FromArgb(210, 232, 248);
            ClientSize = new Size(400, 462);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(txtLogin);
            Controls.Add(label2);
            Controls.Add(txtSenha);
            Controls.Add(chkMostrar);
            Controls.Add(btnLogar);
            Controls.Add(lklCriarC);
            Controls.Add(lblErroLo);
            Controls.Add(lblErroSe);
            FormBorderStyle = FormBorderStyle.None;
            Name = "TelaLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtLogin;
        private TextBox txtSenha;
        private CheckBox chkMostrar;
        private Button btnLogar;
        private LinkLabel lklCriarC;
        private Label lblErroLo;
        private Label lblErroSe;
        private Label label3;
    }
}

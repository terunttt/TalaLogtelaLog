namespace TalaLogtelaLog
{
    partial class Login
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
            panel1 = new Panel();
            label2 = new Label();
            lblInvalidol = new Label();
            lblInvalidoll = new Label();
            lblSenha = new Label();
            label1 = new Label();
            txtSenha = new TextBox();
            txtUsuario = new TextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lblInvalidol);
            panel1.Controls.Add(lblInvalidoll);
            panel1.Controls.Add(lblSenha);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtSenha);
            panel1.Controls.Add(txtUsuario);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(472, 214);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.AppWorkspace;
            label2.Location = new Point(207, 116);
            label2.Name = "label2";
            label2.Size = new Size(34, 15);
            label2.TabIndex = 6;
            label2.Text = "Enter";
            // 
            // lblInvalidol
            // 
            lblInvalidol.AutoSize = true;
            lblInvalidol.Location = new Point(21, 61);
            lblInvalidol.Name = "lblInvalidol";
            lblInvalidol.Size = new Size(133, 15);
            lblInvalidol.TabIndex = 5;
            lblInvalidol.Text = "Login ou senha invalido";
            lblInvalidol.Visible = false;
            // 
            // lblInvalidoll
            // 
            lblInvalidoll.AutoSize = true;
            lblInvalidoll.Location = new Point(21, 139);
            lblInvalidoll.Name = "lblInvalidoll";
            lblInvalidoll.Size = new Size(133, 15);
            lblInvalidoll.TabIndex = 4;
            lblInvalidoll.Text = "Login ou senha invalido";
            lblInvalidoll.Visible = false;
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Location = new Point(21, 95);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(39, 15);
            lblSenha.TabIndex = 3;
            lblSenha.Text = "Senha";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 8);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 2;
            label1.Text = "Usuario";
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(21, 113);
            txtSenha.Name = "txtSenha";
            txtSenha.PasswordChar = '*';
            txtSenha.Size = new Size(435, 23);
            txtSenha.TabIndex = 1;
            txtSenha.KeyUp += txtSenha_KeyUp;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(21, 35);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(435, 23);
            txtUsuario.TabIndex = 0;
            txtUsuario.KeyUp += txtUsuario_KeyUp;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(496, 253);
            Controls.Add(panel1);
            Name = "Login";
            Text = "Login";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblInvalidol;
        private Label lblInvalidoll;
        private Label lblSenha;
        private Label label1;
        private TextBox txtSenha;
        private TextBox txtUsuario;
        private Label label2;
    }
}

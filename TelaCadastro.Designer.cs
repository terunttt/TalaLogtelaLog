namespace TalaLogtelaLog
{
    partial class Cadastrar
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
            panel1 = new Panel();
            chkOperador = new CheckBox();
            chkVendedor = new CheckBox();
            lblVazioll = new Label();
            lblVazio = new Label();
            txtTelefoneUser = new MaskedTextBox();
            lblSalvo = new Label();
            btnSalvarUser = new Button();
            chkAdmin = new CheckBox();
            txtNomeUser = new TextBox();
            txtNomee = new TextBox();
            txtEmailUser = new TextBox();
            txtSenhaUser = new TextBox();
            label6 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            lblNome = new Label();
            button1 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(button1);
            panel1.Controls.Add(chkOperador);
            panel1.Controls.Add(chkVendedor);
            panel1.Controls.Add(lblVazioll);
            panel1.Controls.Add(lblVazio);
            panel1.Controls.Add(txtTelefoneUser);
            panel1.Controls.Add(lblSalvo);
            panel1.Controls.Add(btnSalvarUser);
            panel1.Controls.Add(chkAdmin);
            panel1.Controls.Add(txtNomeUser);
            panel1.Controls.Add(txtNomee);
            panel1.Controls.Add(txtEmailUser);
            panel1.Controls.Add(txtSenhaUser);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lblNome);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(436, 365);
            panel1.TabIndex = 0;
            // 
            // chkOperador
            // 
            chkOperador.AutoSize = true;
            chkOperador.Location = new Point(13, 161);
            chkOperador.Name = "chkOperador";
            chkOperador.Size = new Size(76, 19);
            chkOperador.TabIndex = 18;
            chkOperador.Text = "Operador";
            chkOperador.UseVisualStyleBackColor = true;
            // 
            // chkVendedor
            // 
            chkVendedor.AutoSize = true;
            chkVendedor.Location = new Point(13, 132);
            chkVendedor.Name = "chkVendedor";
            chkVendedor.Size = new Size(76, 19);
            chkVendedor.TabIndex = 17;
            chkVendedor.Text = "Vendedor";
            chkVendedor.UseVisualStyleBackColor = true;
            // 
            // lblVazioll
            // 
            lblVazioll.AutoSize = true;
            lblVazioll.Location = new Point(58, 60);
            lblVazioll.Name = "lblVazioll";
            lblVazioll.Size = new Size(124, 15);
            lblVazioll.TabIndex = 16;
            lblVazioll.Text = "NÂO PODE SER VAZIO";
            lblVazioll.Visible = false;
            // 
            // lblVazio
            // 
            lblVazio.AutoSize = true;
            lblVazio.Location = new Point(113, 8);
            lblVazio.Name = "lblVazio";
            lblVazio.Size = new Size(124, 15);
            lblVazio.TabIndex = 15;
            lblVazio.Text = "NÂO PODE SER VAZIO";
            lblVazio.Visible = false;
            // 
            // txtTelefoneUser
            // 
            txtTelefoneUser.Location = new Point(13, 298);
            txtTelefoneUser.Mask = "(999) 0 0000-0000";
            txtTelefoneUser.Name = "txtTelefoneUser";
            txtTelefoneUser.Size = new Size(378, 23);
            txtTelefoneUser.TabIndex = 14;
            // 
            // lblSalvo
            // 
            lblSalvo.AutoSize = true;
            lblSalvo.Location = new Point(26, 324);
            lblSalvo.Name = "lblSalvo";
            lblSalvo.Size = new Size(179, 15);
            lblSalvo.TabIndex = 13;
            lblSalvo.Text = "Novo usuário salvo com sucesso";
            lblSalvo.Visible = false;
            // 
            // btnSalvarUser
            // 
            btnSalvarUser.Location = new Point(316, 327);
            btnSalvarUser.Name = "btnSalvarUser";
            btnSalvarUser.Size = new Size(75, 23);
            btnSalvarUser.TabIndex = 12;
            btnSalvarUser.Text = "Salvar";
            btnSalvarUser.UseVisualStyleBackColor = true;
            btnSalvarUser.Click += btnSalvarUser_Click;
            // 
            // chkAdmin
            // 
            chkAdmin.AutoSize = true;
            chkAdmin.Location = new Point(13, 107);
            chkAdmin.Name = "chkAdmin";
            chkAdmin.Size = new Size(67, 19);
            chkAdmin.TabIndex = 11;
            chkAdmin.Text = "Gerente";
            chkAdmin.UseVisualStyleBackColor = true;
            chkAdmin.CheckedChanged += chkAdmin_CheckedChanged;
            // 
            // txtNomeUser
            // 
            txtNomeUser.Location = new Point(13, 26);
            txtNomeUser.Name = "txtNomeUser";
            txtNomeUser.Size = new Size(378, 23);
            txtNomeUser.TabIndex = 9;
            txtNomeUser.KeyUp += txtNomeUser_KeyUp;
            // 
            // txtNomee
            // 
            txtNomee.Location = new Point(13, 205);
            txtNomee.Name = "txtNomee";
            txtNomee.Size = new Size(378, 23);
            txtNomee.TabIndex = 8;
            txtNomee.KeyUp += txtNomee_KeyUp;
            // 
            // txtEmailUser
            // 
            txtEmailUser.Location = new Point(13, 252);
            txtEmailUser.Name = "txtEmailUser";
            txtEmailUser.Size = new Size(378, 23);
            txtEmailUser.TabIndex = 7;
            txtEmailUser.KeyUp += txtEmailUser_KeyUp;
            // 
            // txtSenhaUser
            // 
            txtSenhaUser.Location = new Point(13, 78);
            txtSenhaUser.Name = "txtSenhaUser";
            txtSenhaUser.Size = new Size(378, 23);
            txtSenhaUser.TabIndex = 6;
            txtSenhaUser.KeyUp += txtSenhaUser_KeyUp;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(13, 280);
            label6.Name = "label6";
            label6.Size = new Size(51, 15);
            label6.TabIndex = 5;
            label6.Text = "Telefone";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(13, 234);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 3;
            label4.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 60);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 2;
            label3.Text = "Senha";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 8);
            label2.Name = "label2";
            label2.Size = new Size(98, 15);
            label2.TabIndex = 1;
            label2.Text = "Nome de usuario";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(13, 187);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(40, 15);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome";
            // 
            // button1
            // 
            button1.Location = new Point(235, 327);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 19;
            button1.Text = " Atualizar";
            button1.UseVisualStyleBackColor = true;
            // 
            // Cadastrar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 389);
            Controls.Add(panel1);
            Name = "Cadastrar";
            Text = "Cadastrar Funcionario";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private CheckBox chkAdmin;
        private TextBox txtNomeUser;
        private TextBox txtNomee;
        private TextBox txtEmailUser;
        private TextBox txtSenhaUser;
        private Label label6;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label lblNome;
        private Button btnSalvarUser;
        private Label lblSalvo;
        private MaskedTextBox txtTelefoneUser;
        private Label lblVazio;
        private Label lblVazioll;
        private CheckBox chkOperador;
        private CheckBox chkVendedor;
        private Button button1;
    }
}
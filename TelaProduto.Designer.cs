namespace TalaLogtelaLog
{
    partial class TelaProduto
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
            ltsProduto = new ListBox();
            txtPesquisaProduto = new TextBox();
            button1 = new Button();
            txtNomeProduto = new TextBox();
            mskPreco = new MaskedTextBox();
            btnAdicionarProduto = new Button();
            SuspendLayout();
            // 
            // ltsProduto
            // 
            ltsProduto.FormattingEnabled = true;
            ltsProduto.ItemHeight = 15;
            ltsProduto.Location = new Point(12, 45);
            ltsProduto.Name = "ltsProduto";
            ltsProduto.Size = new Size(353, 364);
            ltsProduto.TabIndex = 0;
            // 
            // txtPesquisaProduto
            // 
            txtPesquisaProduto.Location = new Point(12, 12);
            txtPesquisaProduto.Name = "txtPesquisaProduto";
            txtPesquisaProduto.Size = new Size(192, 23);
            txtPesquisaProduto.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(543, 94);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "Excluir";
            button1.UseVisualStyleBackColor = true;
            // 
            // txtNomeProduto
            // 
            txtNomeProduto.Location = new Point(388, 60);
            txtNomeProduto.Name = "txtNomeProduto";
            txtNomeProduto.Size = new Size(178, 23);
            txtNomeProduto.TabIndex = 3;
            // 
            // mskPreco
            // 
            mskPreco.Location = new Point(572, 60);
            mskPreco.Mask = "999,99";
            mskPreco.Name = "mskPreco";
            mskPreco.Size = new Size(46, 23);
            mskPreco.TabIndex = 4;
            mskPreco.ValidatingType = typeof(int);
            // 
            // btnAdicionarProduto
            // 
            btnAdicionarProduto.Location = new Point(462, 94);
            btnAdicionarProduto.Name = "btnAdicionarProduto";
            btnAdicionarProduto.Size = new Size(75, 23);
            btnAdicionarProduto.TabIndex = 5;
            btnAdicionarProduto.Text = "add";
            btnAdicionarProduto.UseVisualStyleBackColor = true;
            btnAdicionarProduto.Click += btnAdicionarProduto_Click;
            // 
            // TelaProduto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAdicionarProduto);
            Controls.Add(mskPreco);
            Controls.Add(txtNomeProduto);
            Controls.Add(button1);
            Controls.Add(txtPesquisaProduto);
            Controls.Add(ltsProduto);
            Name = "TelaProduto";
            Text = "TelaProduto";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox ltsProduto;
        private TextBox txtPesquisaProduto;
        private Button button1;
        private TextBox txtNomeProduto;
        private MaskedTextBox mskPreco;
        private Button btnAdicionarProduto;
    }
}
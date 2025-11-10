namespace TalaLogtelaLog
{
    partial class FormRelatorioUsuarios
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
            lstUsuarios = new ListBox();
            txtPesquisaCliente = new TextBox();
            btnExcluir = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // lstUsuarios
            // 
            lstUsuarios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstUsuarios.Font = new Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lstUsuarios.FormattingEnabled = true;
            lstUsuarios.HorizontalScrollbar = true;
            lstUsuarios.ItemHeight = 15;
            lstUsuarios.Location = new Point(12, 58);
            lstUsuarios.Name = "lstUsuarios";
            lstUsuarios.Size = new Size(759, 334);
            lstUsuarios.TabIndex = 0;
            lstUsuarios.SelectedIndexChanged += lstUsuarios_SelectedIndexChanged;
            // 
            // txtPesquisaCliente
            // 
            txtPesquisaCliente.Location = new Point(12, 29);
            txtPesquisaCliente.Name = "txtPesquisaCliente";
            txtPesquisaCliente.Size = new Size(55, 23);
            txtPesquisaCliente.TabIndex = 1;
            txtPesquisaCliente.TextChanged += txtPesquisaCliente_TextChanged;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(87, 29);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(75, 23);
            btnExcluir.TabIndex = 2;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 11);
            label1.Name = "label1";
            label1.Size = new Size(32, 15);
            label1.TabIndex = 3;
            label1.Text = "Id 🔍";
            // 
            // FormRelatorioUsuarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(783, 405);
            Controls.Add(label1);
            Controls.Add(btnExcluir);
            Controls.Add(txtPesquisaCliente);
            Controls.Add(lstUsuarios);
            Name = "FormRelatorioUsuarios";
            Text = "FormRelatorioUsuarios";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstUsuarios;
        private TextBox txtPesquisaCliente;
        private Button btnExcluir;
        private Label label1;
    }
}
using System;
using System.Linq;
using System.Windows.Forms;

namespace TalaLogtelaLog
{
    public partial class Sistema : Form
    {
        private static Sistema _instance;
        private Usuario usuarioLogado;

        public Sistema(Usuario usuario)
        {
            InitializeComponent();

            Text = "Sistema / " + usuario.Nome;
            mnuCadastro.Visible = usuario.Credencial.Gerente;
            usuarioLogado = usuario;
        }

        public static Sistema GetInstance(Usuario usuario)
        {
            if (_instance == null || _instance.IsDisposed)
                _instance = new Sistema(usuario);

            return _instance;
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
            Login.GetInstance().Show();
        }

        private void AbrirForm<T>() where T : Form, new()
        {
            foreach (Form f in MdiChildren)
            {
                f.Close();
            }

            Form frm = new T();
            frm.MdiParent = this;
            frm.Show();
        }

        private void usuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm<Cadastrar>();
        }

        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm<FormRelatorioUsuarios>();
        }
        private void produtoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm<TelaProduto>();
        }

        private void lblUltimoAcesso_Click(object sender, EventArgs e)
        {
            if (usuarioLogado?.Credencial != null)
            {
                lblUltimoAcesso.Text = "Último login | " +
                    usuarioLogado.Credencial.UltimoAcesso.ToString("dd/MM/yyyy HH:mm:ss");
            }
        }
    }
}

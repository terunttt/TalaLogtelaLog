using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.Logging;

namespace TalaLogtelaLog
{
    public partial class Login : Form
    {
        public Usuario _usuario;

        private static Login _instance;
        public Login()
        {
            InitializeComponent();           
        }
        public static Login GetInstance()
        {
            if (_instance == null)
            {
                _instance = new Login();
            }
            return _instance;
        }      

        private void txtUsuario_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtSenha.Focus();
                txtSenha.SelectAll();
            }
        }

        private void txtSenha_KeyUp(object sender, KeyEventArgs e)
        {
            
            if (e.KeyCode == Keys.Enter)
            {
                txtUsuario.Focus();
                foreach (Credencial aux in CredencialRepository.FindAllWithUsuario())
                {
                    if (txtUsuario.Text == aux.Nome && Credencial.ComputeSHA256(txtSenha.Text, Credencial.SALT) == aux.Senha)
                    {
                        txtUsuario.Clear();
                        txtSenha.Clear();
                        Sistema.GetInstance(aux.Usuario).Show();
                        Hide();
                        break;
                    }
                    else
                    {
                        lblInvalidol.Visible = true;
                        lblInvalidoll.Visible = true;
                    }

                }

                txtUsuario.Clear();
                txtSenha.Clear();
            }

        }
        
    

        public Usuario GetUsuarioByLogin(String login)
        {
            using (var context = new Repository())
            {
                return context.Usuarios
                    .Include(u => u.Credencial) // garante que Credencial não seja null
                    .FirstOrDefault(u => u.Credencial.Nome == login);
            }
        }   
    }    
}

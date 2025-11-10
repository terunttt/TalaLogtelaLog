using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TalaLogtelaLog
{
    public partial class Cadastrar : Form

    {
        private static Cadastrar _instance;
        public Cadastrar()
        {
            InitializeComponent();
        }
        public static Cadastrar GetInstance()
        {
            if (_instance == null)
            {
                _instance = new Cadastrar();
            }
            return _instance;
        }

        private void txtNomee_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtNomeUser.Focus();
            }
        }

        private void txtNomeUser_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtSenhaUser.Focus();
            }
        }

        private void txtSenhaUser_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtEmailUser.Focus();
            }
        }

        private void txtEmailUser_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtTelefoneUser.Focus();
            }
        }

        private void txtTelefoneUser_KeyUp(object sender, KeyEventArgs e)
        {
            
        }

        private void chkAdmin_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnSalvarUser_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtNomeUser.Text))
            {
                lblVazio.Visible = true;
                lblVazioll.Visible = true;
                txtNomeUser.Clear();    
                txtNomeUser.Focus();    
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSenhaUser.Text))
            {
                lblVazioll.Visible = true;
                lblVazioll.Visible = true;
                txtSenhaUser.Clear();
                txtNomeUser.Clear();
                txtNomeUser.Focus();
                return;
            }
            else
            {
                Credencial credencial = new Credencial();
                credencial.Nome = txtNomeUser.Text;
                credencial.Senha = txtSenhaUser.Text;
                credencial.Gerente = chkAdmin.Checked;
                credencial.Vendedor = chkVendedor.Checked;
                credencial.Operador = chkOperador.Checked;

                Usuario usuario = new Usuario();
                usuario.Nome = txtNomee.Text;
                usuario.Email = txtEmailUser.Text;
                usuario.Telefone = txtTelefoneUser.Text;
                usuario.Credencial = credencial;

                UsuarioRepository.SaveOrUpdate(usuario);
                lblSalvo.Visible = true;
            }
        }
    }
}

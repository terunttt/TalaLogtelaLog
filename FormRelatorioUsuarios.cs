using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using MySqlX.XDevAPI;
using System.ComponentModel;

namespace TalaLogtelaLog
{
    public partial class FormRelatorioUsuarios : Form
    {
        private List<Usuario> usuario;
        public FormRelatorioUsuarios()
        {

            InitializeComponent();
            usuario = new List<Usuario>();
            CarregarUsuarios();
        }
        private void CarregarUsuarios()
        {
            lstUsuarios.Items.Clear();

            using (var db = new Repository())
            {

                usuario = db.Usuarios
                .Include(u => u.Credencial)
                .ToList();

                lstUsuarios.Items.Add("NOME COMPLETO                |      EMAIL         |       TELEFONE          | PERFIL            | ÚLTIMO ACESSO");
                lstUsuarios.Items.Add(new string('-', 100));

                foreach (var u in usuario)
                {
                    string perfil = u.Credencial?.Gerente == true ? "Gerente" : "Comum";
                    string ultimoAcesso = u.Credencial?.UltimoAcesso.ToString("dd/MM/yyyy HH:mm") ?? "—";

                    lstUsuarios.Items.Add(
                        $"{u.Nome,-30} | {u.Email,-25} | {u.Telefone,-13} | {perfil,-8} | {ultimoAcesso}"
                    );
                }
            }
        }

        private void lstUsuarios_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void txtPesquisaCliente_TextChanged(object sender, EventArgs e)
        {            
            string pesquisa = txtPesquisaCliente.Text.Trim().ToLower();            

            var filtrados = usuario
                .Where(c => c.Id.ToString().Contains(pesquisa))
                .ToList();

            lstUsuarios.Items.Clear();
            lstUsuarios.Items.Add("NOME COMPLETO                |      EMAIL         |       TELEFONE          | PERFIL            | ÚLTIMO ACESSO");
            lstUsuarios.Items.Add(new string('-', 100));

            foreach (var u in filtrados)
            {
                string perfil = u.Credencial?.Gerente == true ? "Gerente" : "Comum";
                string ultimoAcesso = u.Credencial?.UltimoAcesso.ToString("dd/MM/yyyy HH:mm") ?? "—";

                lstUsuarios.Items.Add(
                    $"{u.Nome,-30} | {u.Email,-25} | {u.Telefone,-13} | {perfil,-8} | {ultimoAcesso}"
                );
            }

            if (filtrados.Any())
                lstUsuarios.SelectedIndex = 2;
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {            
            if (lstUsuarios.SelectedIndex < 2){
                MessageBox.Show("Selecione um usuário válido para excluir.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            string linha = lstUsuarios.SelectedItem.ToString();
            string nomeUsuario = linha.Split('|')[0].Trim();

            // Confirma exclusão
            DialogResult confirm = MessageBox.Show(
                $"Deseja realmente excluir o usuário '{nomeUsuario}'?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
                return;

            using (var db = new Repository())
            {
                var usuarioExcluir = db.Usuarios
                    .Include(u => u.Credencial)
                    .FirstOrDefault(u => u.Nome == nomeUsuario);

                if (usuarioExcluir != null)
                {                   
                    if (usuarioExcluir.Credencial != null)
                        db.Credenciais.Remove(usuarioExcluir.Credencial);

                    db.Usuarios.Remove(usuarioExcluir);
                    db.SaveChanges();
                }
                else
                {
                    MessageBox.Show("Usuário não encontrado no banco de dados.", "Erro",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }          
            CarregarUsuarios(); 
        }
    }
}
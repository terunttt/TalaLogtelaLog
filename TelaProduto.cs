using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace TalaLogtelaLog
{
    public partial class TelaProduto : Form
    {
        private BindingList<Produto> produto;
        public TelaProduto()
        {
            InitializeComponent();
            produto = new BindingList<Produto>();
            ltsProduto.DataSource = produto;
            ltsProduto.DisplayMember = "DescricaoCompleta";
            CarregarProdutos();
        }

        private void btnAdicionarProduto_Click(object sender, EventArgs e)
        {
            Produto p = new Produto
            {
                Nome = txtNomeProduto.Text,
                Preco = mskPreco.Text
            };

            ProdutoRepository.SaveOrUpdate(p);

            produto.Add(p);

            txtNomeProduto.Clear();
            mskPreco.Clear();
            txtNomeProduto.Focus();
        }
        //EROOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOO
        private void CarregarProdutos()
        {
            using (var db = new Repository())
            {
                var listaDb = db.Produtos.ToList();

                produto.Clear(); 
                foreach (var p in listaDb)
                {
                    ltsProduto.Items.Add(
                       $"{p.Nome,-30} | {p.Preco,-25}"
                   );
                }

            }

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace TalaLogtelaLog
{
    public class ProdutoRepository
    {
        public static void SaveOrUpdate(Produto produto)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    if (produto.Id == 0)
                    {
                        dbContext.Produtos.Add(produto);
                    }
                    else
                    {
                        dbContext.Entry(produto).State
                            = EntityState.Modified;
                    }

                    dbContext.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}

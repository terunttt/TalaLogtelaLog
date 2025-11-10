using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalaLogtelaLog
{
    public class Produto
    {
        public ulong Id { get; set; }
        public string Nome { get; set; }
        public string Preco { get; set; }

        public override string ToString()
        {
            return $"{Nome} - R$ {Preco}";
        }
    }

}

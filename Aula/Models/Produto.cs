using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestao_Empresa.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Tipo { get; set; }
        public int Quantidade { get; set; }
        public int Minimo { get; set; }
        public string Medida { get; set; }
        public string Peso { get; set; }
        public decimal Preco { get; set; }
    }
}

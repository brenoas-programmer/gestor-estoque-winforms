using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestao_Empresa.Models
{
    public class Movimentacao
    {
        public int IdProduto { get; set; }
        public int IdUsuario { get; set; }
        public string Tipo { get; set; }  //Aqui tera apenas dois tipos: "Entrada" ou "Saida"
        public int Quantidade { get; set; }
        public int QuantidadeAnterior { get; set; }
    }
}

using Gestao_Empresa.Models;
using Gestao_Empresa.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestao_Empresa.Services
{
    public class MovimentacaoService
    {
        private MovimentacaoRepository repo = new MovimentacaoRepository();

        public (bool ok, string erro) Registrar(Movimentacao m)
        {
            if (m.Quantidade <= 0)
            {
                return (false, "A quantidade deve ser maior que zero.");
            }
                
            if (m.Tipo != "Entrada" && m.Tipo != "Saida")
            {
                return (false, "Tipo inválido. Use 'Entrada' ou 'Saida'.");
            }

            return repo.RegistrarMovimentacao(m) ? (true, "") : (false, "Erro ao registrar movimentação.");
        }

        public DataTable BuscarPorNomeUsuario(string nome) => repo.BuscarPorNomeUsuario(nome);
    }
}

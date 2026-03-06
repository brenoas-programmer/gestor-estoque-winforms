using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gestao_Empresa.Models;
using Gestao_Empresa.Repositories;
using System.Collections.Generic;

namespace Gestao_Empresa.Services
{
    public class ProdutoService
    {
        private ProdutoRepository repo = new ProdutoRepository();

        public List<Produto> ListarTodos() => repo.ListarTodos();

        public List<Produto> ListarAbaixoDoMinimo() => repo.ListarAbaixoDoMinimo();

        public Produto BuscarPorId(int id) => repo.BuscarPorId(id);

        public List<Produto> BuscarPorNome(string nome) => repo.BuscarPorNome(nome);

        public (bool ok, string erro) Cadastrar(Produto p)
        {
            if (string.IsNullOrWhiteSpace(p.Nome))
            {
                return (false, "O nome do produto é obrigatório.");
            }
                
            if (p.Quantidade < 0)
            {
                return (false, "A quantidade não pode ser negativa.");
            }
                
            if (p.Preco <= 0)
            {
                return (false, "O preço deve ser maior que zero.");
            }
                
            if (p.Minimo > p.Quantidade)
            {
                return (false, "A quantidade mínima não pode ser maior que a quantidade atual.");
            }
                

            return repo.Inserir(p) ? (true, "") : (false, "Erro ao salvar no banco.");
        }

        public (bool ok, string erro) Atualizar(Produto p)
        {
            if (string.IsNullOrWhiteSpace(p.Nome))
            {
                return (false, "O nome do produto é obrigatório.");
            }
                
            if (p.Minimo > p.Quantidade)
            {
                return (false, "A quantidade mínima não pode ser maior que a quantidade atual.");
            }
                
            return repo.Atualizar(p) ? (true, "") : (false, "Erro ao atualizar no banco.");
        }

        public (bool ok, string erro) Excluir(int id)
        {
            if (repo.Excluir(id))
            {
                return (true, "");
            }
            else
            {
                return (false, "Produto não encontrado.");
            }
        }
    }
}

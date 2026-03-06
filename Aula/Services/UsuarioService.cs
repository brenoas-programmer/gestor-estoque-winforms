using Gestao_Empresa.Models;
using Gestao_Empresa.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestao_Empresa.Services
{
    public class UsuarioService
    {
        private UsuarioRepository repo = new UsuarioRepository();

        public (bool ok, int idUser, string nomeUser) Logar(string login, string senhaDigitada)
        {
            var usuario = repo.BuscarPorLogin(login);

            if (usuario == null)
            {
                return (false, 0, null);
            }

            bool senhaValida = BCrypt.Net.BCrypt.Verify(senhaDigitada, usuario.Senha);

            return senhaValida ? (true, usuario.Id, usuario.Nome) : (false, 0, null);
        }

        public (bool ok, string erro) Cadastrar(Usuario u)
        {
            if (string.IsNullOrWhiteSpace(u.Nome))
            {
                return (false, "O nome é obrigatório.");
            }
                
            if (string.IsNullOrWhiteSpace(u.Login))
            {
                return (false, "O login é obrigatório.");
            }
                
            if (string.IsNullOrWhiteSpace(u.Senha))
            {
                return (false, "A senha é obrigatória.");
            }
                

            // Criptografa a senha antes de salvar
            u.Senha = BCrypt.Net.BCrypt.HashPassword(u.Senha);

            if (repo.Inserir(u))
            {
                return (true, "");
            }
            else
            {
                return (false, "Erro ao cadastrar usuário.");
            }
        }
    }
}

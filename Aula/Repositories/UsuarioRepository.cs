using Gestao_Empresa.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestao_Empresa.Repositories
{
    public class UsuarioRepository
    {
        private string bd = Conexao.Bd;

        public Usuario BuscarPorLogin(string login)
        {
            using (var con = new MySqlConnection(bd))
            {
                string sql = "SELECT id_user, nome, login, senha FROM usuario WHERE login = @login";
                var cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@login", login);
                con.Open();
                using (var leitor = cmd.ExecuteReader())
                {
                    if (leitor.Read())
                        return new Usuario //Retorarndo as variaveis la do Models
                        {
                            Id = leitor.GetInt32(leitor.GetOrdinal("id_user")), //GetOrdinal serve para a posição/indice
                            Nome = leitor["nome"].ToString(),
                            Login = leitor["login"].ToString(),
                            Senha = leitor["senha"].ToString(),
                        };
                }
            }
            return null;
        }

        public bool Inserir(Usuario u)
        {
            using (var con = new MySqlConnection(bd))
            {
                string sql = "INSERT INTO usuario (nome, login, senha) VALUES (@nome, @login, @senha)";
                var cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@nome", u.Nome);
                cmd.Parameters.AddWithValue("@login", u.Login);
                cmd.Parameters.AddWithValue("@senha", u.Senha);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}

using Gestao_Empresa.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestao_Empresa.Repositories
{
    public class ProdutoRepository
    {
        private string bd = Conexao.Bd;

        public List<Produto> ListarTodos()
        {
            var lista = new List<Produto>();
            using (var con = new MySqlConnection(bd))
            {
                string sql = "SELECT * FROM produto";
                var da = new MySqlDataAdapter(sql, con);
                var dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow row in dt.Rows) //Esse foreach popula uma lista baseada nos dados de uma DataTable usando um método de mapeamento para cada registro.
                    lista.Add(Mapear(row));
            }
            return lista;
        }

        public List<Produto> ListarAbaixoDoMinimo()
        {
            var lista = new List<Produto>();
            using (var con = new MySqlConnection(bd))
            {
                string sql = "SELECT * FROM produto WHERE quantidade < minimo";
                var da = new MySqlDataAdapter(sql, con);
                var dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow row in dt.Rows)
                    lista.Add(Mapear(row));
            }
            return lista;
        }

        public Produto BuscarPorId(int id)
        {
            using (var con = new MySqlConnection(bd))
            {
                string sql = "SELECT * FROM produto WHERE id_produto = @id";
                var cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                using (var leitor = cmd.ExecuteReader())
                {
                    if (leitor.Read())
                    {
                        return Mapear(leitor);

                    }
                    return null;
                }

            }
        }

        public List<Produto> BuscarPorNome(string nome)
        {
            var lista = new List<Produto>();
            using (var con = new MySqlConnection(bd))
            {
                string sql = "SELECT * FROM produto WHERE nome LIKE @nome";
                var cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@nome", $"%{nome}%");
                var da = new MySqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow row in dt.Rows)
                    lista.Add(Mapear(row));
            }
            return lista;
        }

        public bool Inserir(Produto p)
        {
            using (var con = new MySqlConnection(bd))
            {
                string sql = "INSERT INTO produto (nome, tipo, quantidade, minimo, medida, peso, preco) " +
                             "VALUES (@nome, @tipo, @quantidade, @minimo, @medida, @peso, @preco)";
                var cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@nome", p.Nome);
                cmd.Parameters.AddWithValue("@tipo", p.Tipo);
                cmd.Parameters.AddWithValue("@quantidade", p.Quantidade);
                cmd.Parameters.AddWithValue("@minimo", p.Minimo);
                cmd.Parameters.AddWithValue("@medida", p.Medida);
                cmd.Parameters.AddWithValue("@peso", p.Peso);
                cmd.Parameters.AddWithValue("@preco", p.Preco);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Atualizar(Produto p)
        {
            using (var con = new MySqlConnection(bd))
            {
                string sql = "UPDATE produto SET nome=@nome, tipo=@tipo, quantidade=@quantidade, " +
                             "minimo=@minimo, medida=@medida, peso=@peso, preco=@preco " +
                             "WHERE id_produto=@id";

                var cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", p.Id);
                cmd.Parameters.AddWithValue("@nome", p.Nome);
                cmd.Parameters.AddWithValue("@tipo", p.Tipo);
                cmd.Parameters.AddWithValue("@quantidade", p.Quantidade);
                cmd.Parameters.AddWithValue("@minimo", p.Minimo);
                cmd.Parameters.AddWithValue("@medida", p.Medida);
                cmd.Parameters.AddWithValue("@peso", p.Peso);
                cmd.Parameters.AddWithValue("@preco", p.Preco);
                con.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Excluir(int id)
        {
            using (var con = new MySqlConnection(bd))
            {
                string sql = "DELETE FROM produto WHERE id_produto = @id";
                var cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Converte linha do banco em objeto Produto (versão DataRow)
        private Produto Mapear(DataRow row) => new Produto
        {
            Id = int.Parse(row["id_produto"].ToString()),
            Nome = row["nome"].ToString(),
            Tipo = row["tipo"].ToString(),
            Quantidade = int.Parse(row["quantidade"].ToString()),
            Minimo = int.Parse(row["minimo"].ToString()),
            Medida = row["medida"].ToString(),
            Peso = row["peso"].ToString(),
            Preco = decimal.Parse(row["preco"].ToString()),
        };

        // Converte linha do banco em objeto Produto (versão DataReader)
        private Produto Mapear(MySqlDataReader leitor) => new Produto
        {
            Id = int.Parse(leitor["id_produto"].ToString()),
            Nome = leitor["nome"].ToString(),
            Tipo = leitor["tipo"].ToString(),
            Quantidade = int.Parse(leitor["quantidade"].ToString()),
            Minimo = int.Parse(leitor["minimo"].ToString()),
            Medida = leitor["medida"].ToString(),
            Peso = leitor["peso"].ToString(),
            Preco = decimal.Parse(leitor["preco"].ToString()),
        };
    }
}

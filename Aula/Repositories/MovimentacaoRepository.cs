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
    public class MovimentacaoRepository
    {
        private string bd = Conexao.Bd;

        //Nesse trecho o código registra a movimentação e atualiza o estoque numa única transação
        public bool RegistrarMovimentacao(Movimentacao m) //Variavel 'm' para ser mais resumido
        {
            using (var con = new MySqlConnection(bd)) //Realiza conexão com o Banco de Dados
            {
                con.Open();
                var transacao = con.BeginTransaction(); //Inicia as transações do banco de dados, citadas a baixo
                try
                {
                    // Atualiza quantidade do produto
                    string sqlProduto;

                    if (m.Tipo == "Entrada")
                    {
                        sqlProduto = "UPDATE produto SET quantidade = quantidade + @qtd WHERE id_produto = @id";
                    }
                    else
                    {
                        sqlProduto = "UPDATE produto SET quantidade = quantidade - @qtd WHERE id_produto = @id";
                    }

                    var cmdProduto = new MySqlCommand(sqlProduto, con, transacao);
                    cmdProduto.Parameters.AddWithValue("@qtd", m.Quantidade);
                    cmdProduto.Parameters.AddWithValue("@id", m.IdProduto);
                    cmdProduto.ExecuteNonQuery();

                    // Insere o registro de movimentação e insere tambem o usuario que inseriu
                    string sqlMov = "INSERT INTO movimentacoes " +
                                    "(id_produto, id_user, tipo_movimentacao, quantidade, quantidade_anterior, data_movimentacao) " +
                                    "VALUES (@id_prod, @id_user, @tipo, @qtd, @qtdAnterior, NOW())";

                    var cmdMov = new MySqlCommand(sqlMov, con, transacao);
                    cmdMov.Parameters.AddWithValue("@id_prod", m.IdProduto);
                    cmdMov.Parameters.AddWithValue("@id_user", m.IdUsuario);
                    cmdMov.Parameters.AddWithValue("@tipo", m.Tipo);
                    cmdMov.Parameters.AddWithValue("@qtd", m.Quantidade);
                    cmdMov.Parameters.AddWithValue("@qtdAnterior", m.QuantidadeAnterior);
                    cmdMov.ExecuteNonQuery();

                    transacao.Commit();
                    return true;
                }
                catch
                {
                    transacao.Rollback(); //Se algo der errado o Rollback irá reverter tudo o que foi feito
                    return false;
                }
            }
        }

        // Busca o histórico de movimentações por nome de usuário
        public DataTable BuscarPorNomeUsuario(string nome)
        {
            using (var con = new MySqlConnection(bd))
            {
                string sql = "SELECT u.nome AS 'Usuario Responsavel', " +
                             "p.nome AS 'Produto', p.tipo AS 'Tipo', " +
                             "p.quantidade AS 'Quantidade Atual', " +
                             "p.minimo AS 'Quantidade Minima', " +
                             "p.medida AS 'Medidas', p.peso AS 'Peso', p.preco AS 'Preco', " +
                             "m.quantidade_anterior AS 'Quantidade Anterior', " +
                             "m.tipo_movimentacao AS 'Tipo Movimentacao', " +
                             "m.quantidade AS 'Quantidade Movimentada', " +
                             "m.data_movimentacao AS 'Data' " +
                             "FROM movimentacoes m " +
                             "INNER JOIN produto p ON m.id_produto = p.id_produto " +
                             "INNER JOIN usuario u ON m.id_user = u.id_user " +
                             "WHERE u.nome LIKE @nome " +
                             "ORDER BY m.data_movimentacao DESC";
                var cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@nome", $"%{nome}%"); //Passando esse parametro ele pega tanto um Nome que inicia com a letra digitada, possui ou termina
                var da = new MySqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}

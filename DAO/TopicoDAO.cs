using MySql.Data.MySqlClient;
using projetogrupo.Configs;
using projetogrupo.Models;
using System.Diagnostics;

namespace projetogrupo.DAO
{
    public class TopicoDAO
    {
        private readonly Conexao _conexao;

        public TopicoDAO(Conexao conexao)
        {
            _conexao = conexao;
        }

        public List <Topico> Listar()
        {
            var lista = new List<Topico>();

            var comando = _conexao.CreateCommand("SELECT * FROM topicos;");
            var leitor = (MySqlDataReader)comando.ExecuteReader();

            while (leitor.Read())
            {
                lista.Add(MapearTopico(leitor));
            }

            return lista;
        }

        private static Topico MapearTopico(MySqlDataReader leitor)
        {
            return new Topico
            {
                Id = leitor.GetInt32("id_top"),
                Nome = DAOHelper.GetString(leitor, "nome_top"),
              
            };
        }

        public void Inserir(Topico topico)
        {
            try
            {
                using var con = _conexao.GetConnection();
                string sql = @"INSERT INTO topico (nome_top) 
                VALUES (@nome)";

                using var comando = con.CreateCommand();
                comando.CommandText = sql;
                comando.Parameters.AddWithValue("@nome", topico.Nome); ;

                comando.ExecuteNonQuery();
            }
            catch
            {
                throw;
            }
        }


        public Topico? ObterPorId(int id)
        {
            using var con = _conexao.GetConnection();
            const string sql = @"SELECT id_top, nome_top,
            FROM topico 
            WHERE id_top = @id";

            using var comando = con.CreateCommand();
            comando.CommandText = sql;
            comando.Parameters.AddWithValue("@id", id);

            using var leitor = comando.ExecuteReader();
            if (!leitor.Read())
            {
                return null;
            }
            return new Topico
            {
                Id = leitor.GetInt32("id_top"),
                Nome = leitor.GetString("nome_top"),
            };
        }

        public void Atualizar(Topico topico)
        {
            using var con = _conexao.GetConnection();
            const string sql = @"UPDATE topico 
                SET nome_top = @nome, 
                WHERE id_top = @id";

            using var comando = con.CreateCommand();
            comando.CommandText = sql;
            comando.Parameters.AddWithValue("@nome", topico.Nome);

            comando.ExecuteNonQuery();
        }
        public void Excluir(int id)
        {
            using var con = _conexao.GetConnection();
            const string sql = "DELETE FROM topicos WHERE id_top = @id";
            using var comando = con.CreateCommand();
            comando.CommandText = sql;
            comando.Parameters.AddWithValue("@id", id);
            comando.ExecuteNonQuery();
        }

    }
}

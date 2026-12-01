using MySql.Data.MySqlClient;
using projetogrupo.Configs;
using projetogrupo.Models;
using System.Diagnostics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace projetogrupo.DAO
{
    public class MateriaDAO
    {
        private readonly Conexao _conexao;

        public MateriaDAO(Conexao conexao)
        {
            _conexao = conexao;
        }

        public List<Materia> Listar()
        {
            var lista = new List<Materia>();

            var comando = _conexao.CreateCommand("SELECT * FROM materias;");
            var leitor = (MySqlDataReader)comando.ExecuteReader();

            while (leitor.Read())
            {
                lista.Add(MapearMateria(leitor));
            }

            return lista;
        }

        private static Materia MapearMateria(MySqlDataReader leitor)
        {
            return new Materia
            {
                Id = leitor.GetInt32("id_mat"),
                Nome = DAOHelper.GetString(leitor, "nome_mat"),
                Descricao = DAOHelper.GetString(leitor, "descricao_mat")
            };
        }

        public void Inserir(Materia materia)
        {
            try
            {
                using var con = _conexao.GetConnection();
                string sql = @"INSERT INTO materia (nome_mat, descricao_mat) 
                VALUES (@nome, @descricao)";

                using var comando = con.CreateCommand();
                comando.CommandText = sql;
                comando.Parameters.AddWithValue("@nome", materia.Nome);;
                comando.Parameters.AddWithValue("@descricao", materia.Descricao);

                comando.ExecuteNonQuery();
            }
            catch
            {
                throw;
            }
        }

        public Materia? ObterPorId(int id)
        {
            using var con = _conexao.GetConnection();
            const string sql = @"SELECT id_mat, nome_mat, descricao_mat,
            FROM materia 
            WHERE id_mat = @id";

            using var comando = con.CreateCommand();
            comando.CommandText = sql;
            comando.Parameters.AddWithValue("@id", id);

            using var leitor = comando.ExecuteReader();
            if (!leitor.Read())
            {
                return null;
            }
            return new Materia
            {
                Id = leitor.GetInt32("id_mat"),
                Nome = leitor.GetString("nome_mat"),
                Descricao = leitor.GetString("descricao_mat"),
            };
        }

        public void Atualizar(Materia materia)
        {
            using var con = _conexao.GetConnection();
            const string sql = @"UPDATE materia 
                SET nome_mat = @nome, 
                    descricao_mat = @descricao, 
                WHERE id_mat = @id";

            using var comando = con.CreateCommand();
            comando.CommandText = sql;
            comando.Parameters.AddWithValue("@nome", materia.Nome);
            comando.Parameters.AddWithValue("@descricao", materia.Descricao);

            comando.ExecuteNonQuery();
        }
        public void Excluir(int id)
        {
            using var con = _conexao.GetConnection();
            const string sql = "DELETE FROM materias WHERE id_mat = @id";
            using var comando = con.CreateCommand();
            comando.CommandText = sql;
            comando.Parameters.AddWithValue("@id", id);
            comando.ExecuteNonQuery();
        }

    }
}
   
using Borgazzo2._0.Components.Models;
using MySql.Data.MySqlClient;

namespace Borgazzo2._0.Components.Services
{
    public class AluguelService
    {
        private readonly Connection _connection;

        public AluguelService()
        {
            _connection = new Connection();
        }

        public void AlugarLivro(int livroId, int usuarioId)
        {
            using (MySqlConnection conn = _connection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    INSERT INTO Aluguel
                    (
                        LivroId,
                        UsuarioId,
                        DataAluguel,
                        DataDevolucao
                    )
                    VALUES
                    (
                        @livroId,
                        @usuarioId,
                        @dataAluguel,
                        @dataDevolucao
                    )";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@livroId", livroId);
                cmd.Parameters.AddWithValue("@usuarioId", usuarioId);

                cmd.Parameters.AddWithValue(
                    "@dataAluguel",
                    DateTime.Now
                );

                cmd.Parameters.AddWithValue(
                    "@dataDevolucao",
                    DateTime.Now.AddDays(7)
                );

                cmd.ExecuteNonQuery();
            }
        }

        public void DevolverLivro(int aluguelId)
        {
            using (MySqlConnection conn = _connection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    DELETE FROM Aluguel
                    WHERE Id = @id";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@id", aluguelId);

                cmd.ExecuteNonQuery();
            }
        }


        public List<Aluguel> ListarAlugueis()
        {
            List<Aluguel> alugueis = new();

            using (MySqlConnection conn = _connection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT
                        a.Id,
                        a.LivroId,
                        a.UsuarioId,
                        a.DataAluguel,
                        a.DataDevolucao,

                        l.NomeLivro,

                        u.Nome

                    FROM Aluguel a

                    INNER JOIN Livro l
                        ON a.LivroId = l.Id

                    INNER JOIN Usuario u
                        ON a.UsuarioId = u.Id";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Aluguel aluguel = new Aluguel();

                    aluguel.Id = Convert.ToInt32(reader["Id"]);

                    aluguel.LivroId =
                        Convert.ToInt32(reader["LivroId"]);

                    aluguel.UsuarioId =
                        Convert.ToInt32(reader["UsuarioId"]);

                    aluguel.DataAluguel =
                        Convert.ToDateTime(reader["DataAluguel"]);

                    aluguel.DataDevolucao =
                        Convert.ToDateTime(reader["DataDevolucao"]);

                    aluguel.Livro = new Livro()
                    {
                        NomeLivro = reader["NomeLivro"].ToString()
                    };

                    aluguel.Usuario = new Usuario()
                    {
                        Nome = reader["Nome"].ToString()
                    };

                    alugueis.Add(aluguel);
                }
            }

            return alugueis;
        }

        
        public bool LivroDisponivel(int livroId)
        {
            bool disponivel = true;

            using (MySqlConnection conn = _connection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT COUNT(*)
                    FROM Aluguel
                    WHERE LivroId = @livroId";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@livroId", livroId);

                int quantidade =
                    Convert.ToInt32(cmd.ExecuteScalar());

                if (quantidade > 0)
                {
                    disponivel = false;
                }
            }

            return disponivel;
        }


       
    }
}
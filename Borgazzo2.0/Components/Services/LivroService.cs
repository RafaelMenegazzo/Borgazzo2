using Borgazzo2._0.Components.Models;
using MySql.Data.MySqlClient;

namespace Borgazzo2._0.Components.Services
{
    public class LivroService
    {
        private readonly Connection _connection;

        public LivroService()
        {
            _connection = new Connection();
        }

        public List<Livro> ListarLivros()
        {
            List<Livro> livros = new List<Livro>();

            using (MySqlConnection conn = _connection.GetConnection())
            {
                conn.Open();

                string sql = "SELECT * FROM Livro";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Livro livro = new Livro();

                    livro.Id = Convert.ToInt32(reader["Id"]);
                    livro.NomeLivro = reader["NomeLivro"].ToString();
                    livro.Autor = reader["Autor"].ToString();
                    livro.Editora = reader["Editora"].ToString();
                    livro.Genero = reader["Genero"].ToString();
                    livro.Descricao = reader["Descricao"].ToString();

                    livro.DataLancamento =
                        Convert.ToDateTime(reader["DataLancamento"]);

                    livros.Add(livro);
                }
            }

            return livros;
        }

       
        public void AdicionarLivro(Livro livro)
        {
            using (MySqlConnection conn = _connection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    INSERT INTO Livro
                    (
                        NomeLivro,
                        Autor,
                        Editora,
                        Genero,
                        Descricao,
                        DataLancamento
                    )
                    VALUES
                    (
                        @nome,
                        @autor,
                        @editora,
                        @genero,
                        @descricao,
                        @data
                    )";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@nome", livro.NomeLivro);
                cmd.Parameters.AddWithValue("@autor", livro.Autor);
                cmd.Parameters.AddWithValue("@editora", livro.Editora);
                cmd.Parameters.AddWithValue("@genero", livro.Genero);
                cmd.Parameters.AddWithValue("@descricao", livro.Descricao);
                cmd.Parameters.AddWithValue("@data", livro.DataLancamento);

                cmd.ExecuteNonQuery();
            }
        }

       
        public void ExcluirLivro(int id)
        {
            using (MySqlConnection conn = _connection.GetConnection())
            {
                conn.Open();

                string sql = "DELETE FROM Livro WHERE Id = @id";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }
        }

     
        public void EditarLivro(Livro livro)
        {
            using (MySqlConnection conn = _connection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    UPDATE Livro
                    SET
                        NomeLivro = @nome,
                        Autor = @autor,
                        Editora = @editora,
                        Genero = @genero,
                        Descricao = @descricao,
                        DataLancamento = @data
                    WHERE Id = @id";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@id", livro.Id);
                cmd.Parameters.AddWithValue("@nome", livro.NomeLivro);
                cmd.Parameters.AddWithValue("@autor", livro.Autor);
                cmd.Parameters.AddWithValue("@editora", livro.Editora);
                cmd.Parameters.AddWithValue("@genero", livro.Genero);
                cmd.Parameters.AddWithValue("@descricao", livro.Descricao);
                cmd.Parameters.AddWithValue("@data", livro.DataLancamento);

                cmd.ExecuteNonQuery();
            }
        }


        public Livro BuscarLivroPorId(int id)
        {
            Livro livro = null;

            using (MySqlConnection conn = _connection.GetConnection())
            {
                conn.Open();

                string sql = "SELECT * FROM Livro WHERE Id = @id";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@id", id);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    livro = new Livro();

                    livro.Id = Convert.ToInt32(reader["Id"]);
                    livro.NomeLivro = reader["NomeLivro"].ToString();
                    livro.Autor = reader["Autor"].ToString();
                    livro.Editora = reader["Editora"].ToString();
                    livro.Genero = reader["Genero"].ToString();
                    livro.Descricao = reader["Descricao"].ToString();

                    livro.DataLancamento =
                        Convert.ToDateTime(reader["DataLancamento"]);
                }
            }

            return livro;
        }
    }
}
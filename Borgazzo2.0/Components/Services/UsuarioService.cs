using Borgazzo2._0.Components.Models;
using MySql.Data.MySqlClient;

namespace Borgazzo2._0.Components.Services
{
    public class UsuarioService
    {
        private readonly Connection _connection;

        public UsuarioService()
        {
            _connection = new Connection();
        }

        // CADASTRAR USUÁRIO
        public void CadastrarUsuario(Usuario usuario)
        {
            using (MySqlConnection conn = _connection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    INSERT INTO Usuario
                    (
                        Nome,
                        TipoAcesso,
                        Email,
                        Senha
                    )
                    VALUES
                    (
                        @nome,
                        @tipo,
                        @email,
                        @senha
                    )";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@nome", usuario.Nome);
                cmd.Parameters.AddWithValue("@tipo", usuario.TipoAcesso);
                cmd.Parameters.AddWithValue("@email", usuario.Email);
                cmd.Parameters.AddWithValue("@senha", usuario.Senha);

                cmd.ExecuteNonQuery();
            }
        }

        // LOGIN
        public Usuario Login(string email, string senha)
        {
            Usuario usuario = null;

            using (MySqlConnection conn = _connection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT *
                    FROM Usuario
                    WHERE Email = @email
                    AND Senha = @senha";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@senha", senha);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    usuario = new Usuario();

                    usuario.Id = Convert.ToInt32(reader["Id"]);
                    usuario.Nome = reader["Nome"].ToString();

                    usuario.TipoAcesso =
                        (TIPO_ACESSO)Convert.ToInt32(reader["TipoAcesso"]);

                    usuario.Email = reader["Email"].ToString();
                    usuario.Senha = reader["Senha"].ToString();
                }
            }

            return usuario;
        }

        // LISTAR USUÁRIOS
        public List<Usuario> ListarUsuarios()
        {
            List<Usuario> usuarios = new();

            using (MySqlConnection conn = _connection.GetConnection())
            {
                conn.Open();

                string sql = "SELECT * FROM Usuario";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Usuario usuario = new Usuario();

                    usuario.Id = Convert.ToInt32(reader["Id"]);
                    usuario.Nome = reader["Nome"].ToString();

                    usuario.TipoAcesso =
                        (TIPO_ACESSO)Convert.ToInt32(reader["TipoAcesso"]);

                    usuario.Email = reader["Email"].ToString();

                    usuarios.Add(usuario);
                }
            }

            return usuarios;
        }

        // EXCLUIR USUÁRIO
        public void ExcluirUsuario(int id)
        {
            using (MySqlConnection conn = _connection.GetConnection())
            {
                conn.Open();

                string sql = "DELETE FROM Usuario WHERE Id = @id";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }
        }
    }
}
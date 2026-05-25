
using MySql.Data.MySqlClient;

namespace Borgazzo2._0.Components.Models
{
    public class Connection
    {
        private string _connectionString = "server=localhost;database=borgazzo;uid=root;pwd=1234;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}

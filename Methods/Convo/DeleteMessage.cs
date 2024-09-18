using Backend.Modules;
using MySql.Data.MySqlClient;

namespace Backend.Methods.Convo

{
    public class DeleteMessage
    {
        private MySqlConnection _connection;
        private string _connectionString;

        public DeleteMessage(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "DELETE FROM messages WHERE id = @Id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    int affectedRows = await command.ExecuteNonQueryAsync();
                    return affectedRows > 0;
                }
            }

        }


    }
}
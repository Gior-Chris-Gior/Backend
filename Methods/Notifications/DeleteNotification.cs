namespace Backend.Methods.Notifications
{
    using MySql.Data.MySqlClient;
    using System.Threading.Tasks;

    public class DeleteNotification
    {
        private readonly string _connectionString;

        public DeleteNotification(string connectionString)
        {
            _connectionString = connectionString;
        }
        /// <summary>
        /// CHECK LATER FOR MATCHING ID WITH HTTP SHARED CONTEXT FROM MIDDLEWARE
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> ExecuteAsync(int id)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "DELETE FROM notifications WHERE id = @Id";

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
namespace Backend.Methods.Comments
{
    using MySql.Data.MySqlClient;
    using System.Threading.Tasks;

    public class DeleteComment
    {
        private readonly string _connectionString;

        public DeleteComment(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "DELETE FROM user_comments_on_article WHERE id= @Id";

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

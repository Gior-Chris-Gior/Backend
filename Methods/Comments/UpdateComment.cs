namespace Backend.Methods.Comments
{
    using Backend.Modules;
    using MySql.Data.MySqlClient;
    using System.Threading.Tasks;

    public class UpdateComment
    {
        private readonly string _connectionString;

        public UpdateComment(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<bool> ExecuteAsync(Comment comment)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = @"
                UPDATE user_comments_on_article
                SET comment= @CommentText
                WHERE id=@Id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", comment.Id);
                    command.Parameters.AddWithValue("@CommentText", comment.CommentText);
                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
        }
    }
}

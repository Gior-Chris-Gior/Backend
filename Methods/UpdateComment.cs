namespace Backend.Methods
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
                UPDATE professional_comments_on_article
                SET CommentorId = @CommentorId, Date = @Date, CommentText = @CommentText
                WHERE CommentId = @CommentId";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CommentId", comment.CommentId);
                    command.Parameters.AddWithValue("@CommentorId", comment.CommentorId);
                    command.Parameters.AddWithValue("@Date", comment.Date);
                    command.Parameters.AddWithValue("@CommentText", comment.CommentText);

                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
        }
    }

}

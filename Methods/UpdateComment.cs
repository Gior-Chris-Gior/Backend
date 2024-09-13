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
                SET  comment= @CommentText
                WHERE user_id = @CommentorId AND article_id = @ArticleId";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CommentText", comment.CommentText);
                    command.Parameters.AddWithValue("@CommentorId", comment.CommentorId);
                    command.Parameters.AddWithValue("@ArticleId", comment.ArticleId);
                    

                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
        }
    }

}

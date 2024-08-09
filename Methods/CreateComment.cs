namespace Backend.Methods
{
    using Backend.Modules;
    using MySql.Data.MySqlClient;
    using System;
    using System.Threading.Tasks;

    public class CreateComment
    {
        private readonly string _connectionString;

        public CreateComment(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<bool> ExecuteAsync(Comment comment)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = @"
                INSERT INTO professional_comments_on_article (ArticleId, CommentorId, Date, CommentText)
                VALUES (@ArticleId, @CommentorId, @Date, @CommentText)";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ArticleId", comment.ArticleId);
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

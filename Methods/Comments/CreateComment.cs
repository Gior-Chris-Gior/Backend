namespace Backend.Methods.Comments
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
                INSERT INTO user_comments_on_article (article_id, user_id, comment, created_at)
                VALUES (@ArticleId, @CommentorId, @CommentText, @Created_At)";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ArticleId", comment.ArticleId);
                    command.Parameters.AddWithValue("@CommentorId", comment.CommentorId);
                    command.Parameters.AddWithValue("@CommentText", comment.CommentText);
                    string created_at = comment.created_at is null ? DateTime.Now.ToString() : comment.created_at;
                    command.Parameters.AddWithValue("@Created_At", created_at);
                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
        }
    }

}

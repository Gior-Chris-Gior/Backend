namespace Backend.Methods.Articles
{
    using MySql.Data.MySqlClient;
    using System.Threading.Tasks;

    public class DeleteArticle
    {
        private readonly string _connectionString;

        public DeleteArticle(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            bool affected_rows_delete_comments = false;
            bool affected_rows_delete_article = false;
            bool affected_rows_delete_likes = false;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "DELETE FROM user_comments_on_article WHERE article_id=@Id";
                

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    int affectedRows = await command.ExecuteNonQueryAsync();
                    affected_rows_delete_comments = affectedRows > 0;
                }
                query = "DELETE FROM user_likes_article WHERE article_id = @Id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    int affectedRows = await command.ExecuteNonQueryAsync();
                    affected_rows_delete_likes = affectedRows > 0;
                }
                query = "DELETE FROM article WHERE id = @Id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    int affectedRows = await command.ExecuteNonQueryAsync();
                    affected_rows_delete_article = affectedRows > 0;
                }

                
            }
            return  affected_rows_delete_article ;
        }

        public async Task<bool> ExecuteAsync(int id, string title)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "DELETE FROM article WHERE user_id = @Id AND title = @Title";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    command.Parameters.AddWithValue("Title", title);
                    int affectedRows = await command.ExecuteNonQueryAsync();
                    return affectedRows > 0;
                }
            }
        }
    }

}

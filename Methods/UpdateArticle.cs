namespace Backend.Methods
{
    using Backend.Modules;
    using MySql.Data.MySqlClient;
    using System.Threading.Tasks;

    public class UpdateArticle
    {
        private readonly string _connectionString;

        public UpdateArticle(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<bool> ExecuteAsync(Article article)
        {
            string topicsString = string.Join(",", article.Topics);
          
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"
                    UPDATE article
                    SET title = @Title, user_id = @AuthorId, description = @Description,
                        multimedia = @Multimedia, likes = @Likes, topics = @Topics
                    WHERE id = @Id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", article.Id);
                        command.Parameters.AddWithValue("@Title", article.Title);
                        command.Parameters.AddWithValue("@AuthorId", article.Author);
                        command.Parameters.AddWithValue("@Description", article.Description);
                        command.Parameters.AddWithValue("@Multimedia", article.Multimedia);
                        command.Parameters.AddWithValue("@Likes", article.Likes);
                        command.Parameters.AddWithValue("@Topics", topicsString);

                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        return rowsAffected > 0;
                    }
                }


          
            
        }
    }


}

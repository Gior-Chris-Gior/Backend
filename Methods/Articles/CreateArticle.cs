namespace Backend.Methods.Articles
{
    using Backend.Modules;
    using MySql.Data.MySqlClient;
    using System.Threading.Tasks;

    public class CreateArticle
    {
        private readonly string _connectionString;

        public CreateArticle(string connectionString)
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
                INSERT INTO article (title, description, multimedia, likes, topics, user_id, created_at)
                VALUES (@Title, @Description, @Multimedia, @Likes, @Topics, @AuthorId, @Created_at)";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Title", article.Title);
                    command.Parameters.AddWithValue("@Description", article.Description);
                    command.Parameters.AddWithValue("@Multimedia", article.Multimedia);
                    command.Parameters.AddWithValue("@Likes", article.Likes);
                    command.Parameters.AddWithValue("@Topics", topicsString);
                    command.Parameters.AddWithValue("@AuthorId", article.AuthorId);
                    var createdAt = article.Created_at is null ? DateTime.Now.ToString() : article.Created_at;
                    command.Parameters.AddWithValue("@Created_at", createdAt);

                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
        }
    }

}

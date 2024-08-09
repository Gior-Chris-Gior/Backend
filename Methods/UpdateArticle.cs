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
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = @"
                UPDATE articles
                SET Title = @Title, Author = @Author, Description = @Description,
                    Multimedia = @Multimedia, Likes = @Likes
                WHERE Id = @Id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", article.Id);
                    command.Parameters.AddWithValue("@Title", article.Title);
                    command.Parameters.AddWithValue("@Author", article.Author);
                    command.Parameters.AddWithValue("@Description", article.Description);
                    command.Parameters.AddWithValue("@Multimedia", article.Multimedia);
                    command.Parameters.AddWithValue("@Likes", article.Likes);

                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
        }
    }


}

using MySql.Data.MySqlClient;
using System.Data;

namespace Backend.Methods
{
    /// <summary>
    /// Each part should be in respective folder not grouped up here. This is a temp solution becaus etimeis running out 27.09.2024
    /// </summary>
    public class ModeratorSpecial
    {
        private readonly string _connectionString;


        public ModeratorSpecial(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<List<object>> GetAllUsersList()
        {

            var users = new List<object>(); // List to store only the required fields

            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Query to fetch jobs with author info
                string query = @"
                SELECT id, name, lastname
                FROM user";

                using (var command = new MySqlCommand(query, connection))
                {
                 

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            // Create an anonymous object with the required fields
                            var User = new
                            {
                                Id = reader.GetInt32("id"),
                                Username = $"{reader.GetString("name")} {reader.GetString("lastname")}", // Issuer (name + lastname)
                            };
                            users.Add(User); // Add the anonymous object to the list
                        }
                    }
                }
            }

            return users;
        }

        public async Task<List<object>> GetAllCommentsByUser(int id)
        {

            var comments = new List<object>(); // List to store only the required fields

            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Query to fetch jobs with author info
                string query = @"
                SELECT id, article_id, comment
                FROM user_comments_on_article
                WHERE user_id=@UserId
                ORDER by created_at DESC";

                using (var command = new MySqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("UserId", id);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            // Create an anonymous object with the required fields
                            var Comment = new
                            {
                                Comment = reader.GetString("comment"), // Issuer (name + lastname)
                                OnArticle = reader.GetInt32("article_id")
                            };
                            comments.Add(Comment); // Add the anonymous object to the list
                        }
                    }
                }
            }

            return comments;
        }
    }
}

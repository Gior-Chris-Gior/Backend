using Backend.Modules;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System.Data;
using System.Reflection.PortableExecutable;

namespace Backend.Methods
{
    public class View
    {
        private readonly string _connectionString;

        public View(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<int> MarkonArticle(int user_id, int article_id)
        {
            int result = 1;
            //try checking if exists already...
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Query to fetch articles with author info and their comments
                string query = @"
                    SELECT * FROM user_views_article WHERE user_id=@Id AND article_id=@ArticleId";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", user_id);
                    command.Parameters.AddWithValue("@ArticleId", article_id);


                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)//already liked this
                        {
                            result = 0;
                        }
                    }
                }
            }
            if (result == 0)
            {
                return result;
            }
            else
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"
                    INSERT INTO user_views_article (user_id, article_id)
                    VALUES (@UserId, @ArticleId)";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ArticleId", article_id);
                        command.Parameters.AddWithValue("@UserId", user_id);

                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        if (rowsAffected > 0)
                        {
                            return 1;
                        }
                        else
                        {
                            return -1;
                        }
                    }
                }
            }
        }
    
        public async Task<List<int>> GetArticleIdsUserViewed(int user_id)
        {
        List<int> viewedArticles = new List<int>();


        using (var connection = new MySqlConnection(_connectionString))
        {
           await  connection.OpenAsync();
                string sqlQuery = $"SELECT article_id from user_views_article WHERE user_id=@UserId";
            using (var command = new MySqlCommand(sqlQuery, connection))
            {
                command.Parameters.AddWithValue("@UserId", user_id);
                using (var reader =  await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                            viewedArticles.Add(reader.GetInt32("article_id"));
                    }
                }
            }
        }

        return viewedArticles;
    }

        public async Task<int> MarkonJob(int user_id, int job_id)
        {
            int result = 1;
            //try checking if exists already...
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Query to fetch articles with author info and their comments
                string query = @"
                    SELECT * FROM user_views_job WHERE user_id=@Id AND job_id=@JobId";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", user_id);
                    command.Parameters.AddWithValue("@JobId", job_id);


                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)//already liked this
                        {
                            result = 0;
                        }
                    }
                }
            }
            if (result == 0)
            {
                return result;
            }
            else
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"
                    INSERT INTO user_views_job (user_id, job_id)
                    VALUES (@UserId, @JobId)";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@JobId", job_id);
                        command.Parameters.AddWithValue("@UserId", user_id);

                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        if (rowsAffected > 0)
                        {
                            return 1;
                        }
                        else
                        {
                            return -1;
                        }
                    }
                }
            }
        }

        public async Task<List<int>> GetJobIdsUserViewed(int user_id)
        {
            List<int> viewedJobs = new List<int>();


            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sqlQuery = $"SELECT job_id from user_views_job WHERE user_id=@UserId";
                using (var command = new MySqlCommand(sqlQuery, connection))
                {
                    command.Parameters.AddWithValue("@UserId", user_id);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            viewedJobs.Add(reader.GetInt32("job_id"));
                        }
                    }
                }
            }

            return viewedJobs;
        }

    }
}

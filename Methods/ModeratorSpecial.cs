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


        public async Task<List<int>> GetAllUsersIdsListAsync()
        {

            List<int> users = new List<int>(); // List to store only the required fields

            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Query to fetch jobs with author info
                string query = @"
                SELECT id
                FROM user";

                using (var command = new MySqlCommand(query, connection))
                {


                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            // Create an anonymous object with the required fields

                            int Id = reader.GetInt32("id");
                            users.Add(Id); // Add the anonymous object to the list
                        }
                    }
                }
            }

            return users;
        }

        public List<int> GetAllUsersIdsList()
        {

            List<int> users = new List<int>(); // List to store only the required fields

            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                // Query to fetch jobs with author info
                string query = @"
                SELECT id
                FROM user";

                using (var command = new MySqlCommand(query, connection))
                {


                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Create an anonymous object with the required fields

                            int Id = reader.GetInt32("id");
                            users.Add(Id); // Add the anonymous object to the list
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


        public async Task<int> GetUsersCountAsync()
        {
            int response = 0;

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    // Open the connection synchronously
                    await connection.OpenAsync();

                    // Query to fetch the count of users
                    string query = @"SELECT COUNT(*) FROM user";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader =await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                response = reader.GetInt32(0);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exception and return 0 in case of error
                return 0;
            }

            return response;
        }
        public int GetUsersCount()
        {
            int response = 0;

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    // Open the connection synchronously
                    connection.Open();

                    // Query to fetch the count of users
                    string query = @"SELECT COUNT(*) FROM user";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                response = reader.GetInt32(0);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exception and return 0 in case of error
                return 0;
            }

            return response;
        }

        
  

        public async Task<List<string>> ArticleTopicsOnThemUserCommented(int userId)
        {
            List<string> articleTopics = new List<string>();

            using (var connection = new MySqlConnection(_connectionString))
            {
                // Open the connection synchronously
                await connection.OpenAsync();

                // SQL query to get article IDs from comments table where the user has commented
                string sqlQuery = $"SELECT DISTINCT article_id FROM user_comments_on_article WHERE user_id = @UserId";
                List<int> articleIds = new List<int>();

                // Get all article_ids the user has commented on
                using (var command = new MySqlCommand(sqlQuery, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    using (var reader =  await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            articleIds.Add(reader.GetInt32("article_id")); // assuming article_id is the first column
                        }
                    }
                }

                if (articleIds.Count > 0)
                {
                    // Convert articleIds to a comma-separated string for the next query
                    string articleIdList = string.Join(",", articleIds);

                    // SQL query to get topics from the articles table for the relevant article IDs
                    string topicQuery = $"SELECT topics FROM article WHERE id IN (@ArticleIdList)";
                    using (var topicCommand = new MySqlCommand(topicQuery, connection))
                    {
                        topicCommand.Parameters.AddWithValue($"@ArticleIdList", articleIdList);
                        using (var topicReader = await topicCommand.ExecuteReaderAsync())
                        {
                            while ( await topicReader.ReadAsync())
                            {
                                // Assuming 'topics' is a comma-separated string of article topics
                                string topicsData = topicReader.GetString(0);

                                // Split topics by commas and add to the list (remove empty entries)
                                var topics = topicsData.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                                                        .Select(t => t.Trim()); // Trim extra spaces

                                articleTopics.AddRange(topics);
                            }
                        }
                    }

                    // Remove any duplicates from the list of article topics
                    articleTopics = articleTopics.Distinct().ToList();
                }
            }

            return articleTopics;
        }

        public async Task<List<string>> TopicsFromLikedArticles(int userId)
        {
            List<string> articleTopics = new List<string>();

            using (var connection = new MySqlConnection(_connectionString))
            {
                // Open the connection synchronously
                await connection.OpenAsync();

                // SQL query to get article IDs from comments table where the user has commented
                string sqlQuery = $"SELECT DISTINCT article_id FROM user_likes_article WHERE user_id = {userId}";
                List<int> articleIds = new List<int>();

                // Get all article_ids the user has commented on
                using (var command = new MySqlCommand(sqlQuery, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            articleIds.Add(reader.GetInt32(0)); // assuming article_id is the first column
                        }
                    }
                }

                if (articleIds.Count > 0)
                {
                    // Convert articleIds to a comma-separated string for the next query
                    string articleIdList = string.Join(",", articleIds);

                    // SQL query to get topics from the articles table for the relevant article IDs
                    string topicQuery = $"SELECT topics FROM article WHERE id IN (@ArticleIdList)";
                    using (var topicCommand = new MySqlCommand(topicQuery, connection))
                    {
                        topicCommand.Parameters.AddWithValue("@ArticleIdList", articleIdList);
                        using (var topicReader = await topicCommand.ExecuteReaderAsync())
                        {
                            while (await topicReader.ReadAsync())
                            {
                                // Assuming 'topics' is a comma-separated string of article topics
                                string topicsData = topicReader.GetString(0);

                                // Split topics by commas and add to the list (remove empty entries)
                                var topics = topicsData.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                                                        .Select(t => t.Trim()); // Trim extra spaces

                                articleTopics.AddRange(topics);
                            }
                        }
                    }

                    // Remove any duplicates from the list of article topics
                    articleTopics = articleTopics.Distinct().ToList();
                }
            }

            return articleTopics;
        }

        public async Task<List<string>> TopicsFromAppliedJobs(int userId) { 
            List<string> jobTopics = new List<string>();

            using (var connection = new MySqlConnection(_connectionString))
            {
                // Open the connection synchronously
                await connection.OpenAsync();

                // SQL query to get article IDs from comments table where the user has commented
                string sqlQuery = $"SELECT DISTINCT job_id FROM user_applies_on_job WHERE user_id = {userId}";
                List<int> jobIds = new List<int>();

                // Get all article_ids the user has commented on
                using (var command = new MySqlCommand(sqlQuery, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            jobIds.Add(reader.GetInt32(0)); // assuming article_id is the first column
                        }
                    }
                }

                if (jobIds.Count > 0)
                {
                    // Convert articleIds to a comma-separated string for the next query
                    string job_ids = string.Join(",", jobIds);

                    // SQL query to get topics from the articles table for the relevant article IDs
                    string topicQuery = $"SELECT topics FROM job_post WHERE id IN (@JobIdList)";
                    using (var topicCommand = new MySqlCommand(topicQuery, connection))
                    {
                        topicCommand.Parameters.AddWithValue("@JobIdList", job_ids);
                        using (var topicReader = await topicCommand.ExecuteReaderAsync())
                        {
                            while (await topicReader.ReadAsync())
                            {
                                // Assuming 'topics' is a comma-separated string of article topics
                                string topicsData = topicReader.GetString(0);

                                // Split topics by commas and add to the list (remove empty entries)
                                var topics = topicsData.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                                                        .Select(t => t.Trim()); // Trim extra spaces

                                jobTopics.AddRange(topics);
                            }
                        }
                    }

                    // Remove any duplicates from the list of article topics
                    jobTopics = jobTopics.Distinct().ToList();
                }
            }

            return jobTopics;
        }


        public List<string> TopicsFromViewedArticles(int userId)
        {
            List<string> articleTopics = new List<string>();

            using (var connection = new MySqlConnection(_connectionString))
            {
                // Open the connection synchronously
                connection.Open();

                // SQL query to get article IDs from comments table where the user has commented
                string sqlQuery = $"SELECT DISTINCT article_id FROM user_views_article WHERE user_id = {userId}";
                List<int> articleIds = new List<int>();

                // Get all article_ids the user has commented on
                using (var command = new MySqlCommand(sqlQuery, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            articleIds.Add(reader.GetInt32(0)); // assuming article_id is the first column
                        }
                    }
                }

                if (articleIds.Count > 0)
                {
                    // Convert articleIds to a comma-separated string for the next query
                    string articleIdList = string.Join(",", articleIds);

                    // SQL query to get topics from the articles table for the relevant article IDs
                    string topicQuery = $"SELECT topics FROM article WHERE id IN ({articleIdList})";
                    using (var topicCommand = new MySqlCommand(topicQuery, connection))
                    {
                        using (var topicReader = topicCommand.ExecuteReader())
                        {
                            while (topicReader.Read())
                            {
                                // Assuming 'topics' is a comma-separated string of article topics
                                string topicsData = topicReader.GetString(0);

                                // Split topics by commas and add to the list (remove empty entries)
                                var topics = topicsData.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                                        .Select(t => t.Trim()); // Trim extra spaces

                                articleTopics.AddRange(topics);
                            }
                        }
                    }

                    // Remove any duplicates from the list of article topics
                    articleTopics = articleTopics.Distinct().ToList();
                }
            }

            return articleTopics;
        }

        public List<string> TopicsFromViewedJobs(int userId)
        {
            List<string> jobTopics = new List<string>();

            using (var connection = new MySqlConnection(_connectionString))
            {
                // Open the connection synchronously
                connection.Open();

                // SQL query to get article IDs from comments table where the user has commented
                string sqlQuery = $"SELECT DISTINCT job_id FROM user_views_job WHERE user_id = {userId}";
                List<int> jobIds = new List<int>();

                // Get all article_ids the user has commented on
                using (var command = new MySqlCommand(sqlQuery, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            jobIds.Add(reader.GetInt32(0)); // assuming article_id is the first column
                        }
                    }
                }

                if (jobIds.Count > 0)
                {
                    // Convert articleIds to a comma-separated string for the next query
                    string jobIdList = string.Join(",", jobIds);

                    // SQL query to get topics from the articles table for the relevant article IDs
                    string topicQuery = $"SELECT topics FROM article WHERE id IN ({jobIdList})";
                    using (var topicCommand = new MySqlCommand(topicQuery, connection))
                    {
                        using (var topicReader = topicCommand.ExecuteReader())
                        {
                            while (topicReader.Read())
                            {
                                // Assuming 'topics' is a comma-separated string of article topics
                                string topicsData = topicReader.GetString(0);

                                // Split topics by commas and add to the list (remove empty entries)
                                var topics = topicsData.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                                        .Select(t => t.Trim()); // Trim extra spaces

                                jobTopics.AddRange(topics);
                            }
                        }
                    }

                    // Remove any duplicates from the list of article topics
                    jobTopics = jobTopics.Distinct().ToList();
                }
            }

            return jobTopics;
        }
    }
}

using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Backend.Methods
{
    public class RecommendationService
    {
        private MySqlConnection _connection;
        private string _connectionString;

        public RecommendationService(string connectionString)
        {
            this._connectionString = connectionString;
        }

        public async Task<List<string>> UserInterests(int userId)
        {
            try
            {
                // Open the connection to the database
                this._connection = new MySqlConnection(this._connectionString);
                await this._connection.OpenAsync();

                // SQL query to select interests from the user table by userId
                string sqlQuery = $"SELECT interests FROM user WHERE id = {userId}";

                using (MySqlCommand command = new MySqlCommand(sqlQuery, this._connection))
                {
                    // Execute the query and get the interests as a string
                    string interestsData = (string)await command.ExecuteScalarAsync();

                    // Check if the interests string is not null or empty
                    if (!string.IsNullOrEmpty(interestsData))
                    {
                        // Split the string by commas (or any delimiter used in the database) and return as a list
                        List<string> interestsList = interestsData.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                                                                  .Select(i => i.Trim()) // Trim any extra spaces around the words
                                                                  .ToList();
                        return interestsList;
                    }
                    else
                    {
                        return new List<string>(); // Return an empty list if no interests are found
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the error if something goes wrong
                Console.WriteLine("Error retrieving user interests: " + ex.Message);
                return new List<string>(); // Return an empty list in case of an error
            }
            finally
            {
                // Ensure the database connection is closed
                await this._connection.CloseAsync();
            }
        }


        
        public async Task<List<string>> ArticleTopicsOnThemUserCommented(int userId)
        {
            List<string> articleTopics = new List<string>();

            try
            {
                this._connection = new MySqlConnection(this._connectionString);
                await this._connection.OpenAsync();

                // SQL query to get article IDs from comments table where the user has commented
                string sqlQuery = $"SELECT DISTINCT article_id FROM comments WHERE user_id = {userId}";
                List<int> articleIds = new List<int>();

                // Get all article_ids the user has commented on
                using (MySqlCommand command = new MySqlCommand(sqlQuery, this._connection))
                {
                    using (MySqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            articleIds.Add(reader.GetInt32(0)); // assuming article_id is the first column
                        }
                    }
                }

                // Check if we found any article IDs
                if (articleIds.Count > 0)
                {
                    // Convert articleIds to a comma-separated string for the next query
                    string articleIdList = string.Join(",", articleIds);

                    // SQL query to get topics from the articles table for the relevant article IDs
                    string topicQuery = $"SELECT topics FROM articles WHERE id IN ({articleIdList})";
                    using (MySqlCommand topicCommand = new MySqlCommand(topicQuery, this._connection))
                    {
                        using (MySqlDataReader topicReader = await topicCommand.ExecuteReaderAsync())
                        {
                            while (topicReader.Read())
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
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving article topics: " + ex.Message);
            }
            finally
            {
                await this._connection.CloseAsync();
            }

            return articleTopics;
        }




        public async Task<List<string>> TopicsFromLikedArticles(int userId)
        {
            List<string> likedArticleTopics = new List<string>();

            try
            {
                // Open the connection to the database
                this._connection = new MySqlConnection(this._connectionString);
                await this._connection.OpenAsync();

                // Step 1: Get all the article IDs liked by the user from the user_likes_articles table
                string sqlQuery = $"SELECT DISTINCT article_id FROM user_likes_articles WHERE user_id = {userId}";
                List<int> likedArticleIds = new List<int>();

                using (MySqlCommand command = new MySqlCommand(sqlQuery, this._connection))
                {
                    using (MySqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            likedArticleIds.Add(reader.GetInt32(0)); // Assuming article_id is the first column
                        }
                    }
                }

                // Step 2: If the user has liked articles, get the topics for those articles
                if (likedArticleIds.Count > 0)
                {
                    // Convert likedArticleIds to a comma-separated string
                    string articleIdList = string.Join(",", likedArticleIds);

                    // Step 3: Query the articles table to get the topics of the liked articles
                    string topicQuery = $"SELECT topics FROM articles WHERE id IN ({articleIdList})";

                    using (MySqlCommand topicCommand = new MySqlCommand(topicQuery, this._connection))
                    {
                        using (MySqlDataReader topicReader = await topicCommand.ExecuteReaderAsync())
                        {
                            while (topicReader.Read())
                            {
                                // Assuming 'topics' is a comma-separated string of topics in the articles table
                                string topicsData = topicReader.GetString(0);

                                // Split the topics by commas and trim any spaces
                                var topics = topicsData.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                                                       .Select(t => t.Trim());

                                likedArticleTopics.AddRange(topics);
                            }
                        }
                    }

                    // Step 4: Remove duplicates from the list of topics
                    likedArticleTopics = likedArticleTopics.Distinct().ToList();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving liked article topics: " + ex.Message);
            }
            finally
            {
                // Ensure the connection is closed
                await this._connection.CloseAsync();
            }

            return likedArticleTopics;
        }



        public async Task<List<int>> GetArticleIdsByUserInterests(List<string> userInterests)
        {
            var articleIds = new List<int>();

            if (userInterests == null || !userInterests.Any())
            {
                return articleIds; // Return empty list if no interests are provided
            }

            try
            {
                this._connection = new MySqlConnection(this._connectionString);
                await this._connection.OpenAsync();

                // Prepare SQL query to fetch article IDs where any topic matches the user interests
                // Escaping and parameterizing the interests to avoid SQL injection
                var interestParameters = userInterests.Select((_, index) => $"@interest{index}").ToArray();
                var sqlQuery = $@"
                SELECT DISTINCT a.id
                FROM articles a
                JOIN article_topics at ON a.id = at.article_id
                WHERE at.topic IN ({string.Join(", ", interestParameters)})";

                using (MySqlCommand command = new MySqlCommand(sqlQuery, this._connection))
                {
                    // Add parameters to the SQL command
                    for (int i = 0; i < userInterests.Count; i++)
                    {
                        command.Parameters.AddWithValue($"@interest{i}", userInterests[i]);
                    }

                    using (MySqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            articleIds.Add(reader.GetInt32(0)); // Assuming article ID is the first column
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching article IDs: " + ex.Message);
            }
            finally
            {
                // Ensure the connection is closed
                if (this._connection != null && this._connection.State == System.Data.ConnectionState.Open)
                {
                    await this._connection.CloseAsync();
                }
            }

            return articleIds;
        }


    }
}

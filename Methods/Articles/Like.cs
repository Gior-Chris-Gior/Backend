namespace Backend.Methods.Comments
{
    using Backend.Modules;
    using MySql.Data.MySqlClient;
    using Mysqlx.Crud;
    using MySqlX.XDevAPI.Relational;
    using System;
    using System.Data;
    using System.Threading.Tasks;
    using System.Xml.Linq;

    public class Like
    {
        private readonly string _connectionString;

        public Like(string connectionString)
        {
            _connectionString = connectionString;
        }
        /// <summary>
        /// 1 succeed, 0 already liked, -1 failed to insert
        /// </summary>
        /// <param name="user_id"></param>
        /// <param name="article_id"></param>
        /// <returns></returns>
        public async Task<int> Add(int user_id, int article_id)
        {
            int result  = 1;
            //try checking if exists already...
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Query to fetch articles with author info and their comments
                string query = @"
                    SELECT * FROM user_likes_article WHERE user_id=@Id AND article_id=@ArticleId";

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
            if (result==0)
            {
                return result;
            }
            else
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"
                    INSERT INTO user_likes_article (user_id, article_id)
                    VALUES (@UserId, @ArticleId)";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ArticleId", article_id);
                        command.Parameters.AddWithValue("@UserId", user_id);

                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        if(rowsAffected > 0)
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
        public async Task<bool> Check(int user_id, int article_id)
        {
            bool hasLiked = false;

            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Query to check if the user has already liked the article
                string query = @"
                SELECT * FROM user_likes_article WHERE user_id=@UserId AND article_id=@ArticleId";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", user_id);
                    command.Parameters.AddWithValue("@ArticleId", article_id);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            hasLiked = true; // If there are rows, the user has liked the article
                        }
                    }
                }
            }

            return hasLiked;
        }

        /// <summary>
        /// 1 if deletion succeed, 0 if is not liked, -1 if error in removing like
        /// </summary>
        /// <param name="user_id"></param>
        /// <param name="article_id"></param>
        /// <returns></returns>
        public async Task<int> Remove(int user_id, int article_id)
        {
            int result = 0;
            //try checking if exists already...
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Query to fetch articles with author info and their comments
                string query = @"
                    SELECT * FROM user_likes_article WHERE user_id=@Id AND article_id=@ArticleId";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", user_id);
                    command.Parameters.AddWithValue("@ArticleId", article_id);


                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)//already liked this
                        {
                            result = 1;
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
                    DELETE FROM user_likes_article WHERE user_id=@UserId AND article_id=@ArticleId";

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
        
        /// <summary>
        /// Updates article for the new likes it has acquired
        /// </summary>
        /// <param name="article_id"></param>
        /// <returns></returns>
        public async Task<bool?> UpdateArticle(int article_id)
        {
            int result=-1;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Query to fetch articles with author info and their comments
                string query = @"
                    SELECT Count(*) FROM user_likes_article WHERE article_id=@ArticleId";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ArticleId", article_id);

                    using (var reader = await command.ExecuteReaderAsync())
                    {

                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                result = reader.GetInt32(0);
                            }
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
            if (result == -1)
            {
                return false;
            }
            else
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"
                    UPDATE article SET likes=@Likes WHERE id=@ArticleId";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ArticleId", article_id);
                        command.Parameters.AddWithValue("@Likes", result);

                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        return rowsAffected > 0;
                    }
                }
            }
            
        }

    }

}

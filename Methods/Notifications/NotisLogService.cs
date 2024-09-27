using Backend.Modules;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Reflection;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Backend.Methods.Notifications
{
    public class NotisLogService
    {
        private readonly string _connectionString;

        public NotisLogService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<bool?> ArticleNotification(int executor_id, int article_id, string action)
        {
            bool response = false;

            //Find target id
            int target_id = -1;
            string username = string.Empty; // Initialize username to prevent null reference
            string title = string.Empty;    // Initialize title to prevent null reference
            string context = string.Empty;  // Initialize context

            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Fetch the target_id and title from the article
                string query = @"SELECT user_id, title FROM article WHERE id=@Id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", article_id);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            target_id = reader.GetInt32("user_id"); // Get target user_id
                            title = reader.GetString("title"); // Get title
                        }
                    }
                }

                // Fetch the username from the user table
                query = @"SELECT name, lastname FROM user WHERE id=@Id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", executor_id);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            username = reader.GetString("name") + " " + reader.GetString("lastname");
                        }
                    }
                }
            }

            // Only proceed if target_id is valid
            if (target_id != -1)
            {
                if (executor_id == target_id)
                {
                    username = username + " (You)";
                }
                if (action == "like")
                {
                    context = $"{username} liked your article (title: {title})";
                }
                else if (action == "dislike")
                {
                    context = $"{username} removed like from your article (title: {title})";
                }
                else if (action == "comment")
                {
                    
                    context = $"{username} posted a new comment on an article you posted(title: {title})";
                }
                else
                {
                    return null; // Return null if the action is neither like nor dislike
                }

                // Insert notification into the notifications table
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = @"
                        INSERT INTO notifications (content, user_id, date, type, source_id)
                        VALUES (@Content, @UserId, @Date, @Type, @SourceId)";

                    using (var command = new MySqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Content", context); // String content
                        command.Parameters.AddWithValue("@UserId", target_id); // Int user_id
                        command.Parameters.AddWithValue("@Date", DateTime.Now.ToString()); // Date as string
                        command.Parameters.AddWithValue("@Type", action); // Action type as string
                        command.Parameters.AddWithValue("@SourceId", executor_id); // Int executor_id

                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        return rowsAffected > 0; // Return true if rows are affected
                    }
                }
            }
            else
            {
                return null; // Return null if the target_id wasn't found
            }
        }

        public async Task<bool?> MessageNotification(int executor_id, int target_id, string context)
        {
            string executor_usrname = string.Empty;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();


                // Fetch the username from the user table
                string query = @"SELECT name, lastname FROM user WHERE id=@Id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", executor_id);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            executor_usrname = reader.GetString("name") + " " + reader.GetString("lastname");
                        }
                    }
                }


                // Insert notification into the notifications table


                string insertQuery = @"
                        INSERT INTO notifications (content, user_id, date, type, source_id)
                        VALUES (@Content, @UserId, @Date, @Type, @SourceId)";

                using (var command = new MySqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@Content", $"{executor_usrname} sent you a message: {context}"); // String content
                    command.Parameters.AddWithValue("@UserId", target_id); // Int user_id
                    command.Parameters.AddWithValue("@Date", DateTime.Now.ToString()); // Date as string
                    command.Parameters.AddWithValue("@Type", "message"); // Action type as string
                    command.Parameters.AddWithValue("@SourceId", executor_id); // Int executor_id

                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0; // Return true if rows are affected
                }
            }

        }

        public async Task<bool?> FriendNotification(int executor_id, int target_id, string action)
        {
            string executor_usrname = string.Empty;
            string context = string.Empty;
            
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();


                // Fetch the username from the user table
                string query = @"SELECT name, lastname FROM user WHERE id=@Id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", executor_id);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            executor_usrname = reader.GetString("name") + " " + reader.GetString("lastname");
                        }
                    }
                }


                // Insert notification into the notifications table
                if (action == "send")
                {
                    context = $"{executor_usrname} sent you a friend request!";
                }
                else if (action == "decline")
                {
                    context = $"{executor_usrname} declined your friend request!";
                }
                else if (action == "block")
                {
                    context = $"{executor_usrname} blocked you!!!";
                }
                else if (action == "unblock")
                {
                    context = $"{executor_usrname} unblocked you!!!";
                }
                else if (action == "accept")
                {
                    context = $"{executor_usrname} accepted your friend request!!!";
                }

                string insertQuery = @"
                        INSERT INTO notifications (content, user_id, date, type, source_id)
                        VALUES (@Content, @UserId, @Date, @Type, @SourceId)";

                using (var command = new MySqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@Content", context); // String content
                    command.Parameters.AddWithValue("@UserId", target_id); // Int user_id
                    command.Parameters.AddWithValue("@Date", DateTime.Now.ToString()); // Date as string
                    command.Parameters.AddWithValue("@Type", "friends network request"); // Action type as string
                    command.Parameters.AddWithValue("@SourceId", executor_id); // Int executor_id

                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0; // Return true if rows are affected
                }
            }

        }

        public async Task<bool?> JobNotification(int executor_id, int job_id, string action)
        {
            bool response = false;

            //Find target id
            int target_id = -1;
            string username = string.Empty; // Initialize username to prevent null reference
            string position = string.Empty;    // Initialize title to prevent null reference
            string context = string.Empty;  // Initialize context

            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Fetch the target_id and title from the article
                string query = @"SELECT issuer_id, position FROM job_post WHERE id=@Id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", job_id);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            target_id = reader.GetInt32("issuer_id"); // Get target user_id
                            position = reader.GetString("position"); // Get title
                        }
                    }
                }

                // Fetch the username from the user table
                query = @"SELECT name, lastname FROM user WHERE id=@Id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", executor_id);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            username = reader.GetString("name") + " " + reader.GetString("lastname");
                        }
                    }
                }
            }

            // Only proceed if target_id is valid
            if (target_id != -1)
            {
                if (action == "apply")
                {
                    context = $"{username} applied to your jop position (position: {position})";
                }
                else if (action == "unapply")
                {
                    context = $"{username} un-applied from your job position (position: {position})";
                }
                else
                {
                    return null; // Return null if the action is neither like nor dislike
                }

                // Insert notification into the notifications table
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = @"
                        INSERT INTO notifications (content, user_id, date, type, source_id)
                        VALUES (@Content, @UserId, @Date, @Type, @SourceId)";

                    using (var command = new MySqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Content", context); // String content
                        command.Parameters.AddWithValue("@UserId", target_id); // Int user_id
                        command.Parameters.AddWithValue("@Date", DateTime.Now.ToString()); // Date as string
                        command.Parameters.AddWithValue("@Type", action); // Action type as string
                        command.Parameters.AddWithValue("@SourceId", executor_id); // Int executor_id

                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        return rowsAffected > 0; // Return true if rows are affected
                    }
                }
            }
            else
            {
                return null; // Return null if the target_id wasn't found
            }
        }


    }
    
}

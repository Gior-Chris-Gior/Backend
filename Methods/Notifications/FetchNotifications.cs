namespace Backend.Methods.Notifications
{
    using Backend.Controllers;
    using Backend.Modules;
    using MySql.Data.MySqlClient;
    using MySqlX.XDevAPI.Common;
    using System.Data;
    using System.Threading.Tasks;

    public class FetchNotifications
    {
        private readonly string _connectionString;
        private static int LIMIT = 10;

        public FetchNotifications(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<List<object>> Fetch(int userId, int pageNumber)
        {
            if (pageNumber < 0)
            {
                return new List<object>();
            }
            int offset = LIMIT * pageNumber;
            List<object> result = new List<object>();
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = @"
                SELECT notifications.id, notifications.content, notifications.date, u1.profile_picture
                FROM notifications
                JOIN user AS u ON u.id = notifications.user_id
                JOIN user AS u1 ON u1.id = notifications.source_id
                WHERE user_id = @UserId
                ORDER by notifications.date DESC
                LIMIT @Limit
                OFFSET @Offset";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@Offset", offset);
                    command.Parameters.AddWithValue("@Limit", LIMIT);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            object toAdd = new 
                            {
                                id = reader.GetInt32("id"),
                                content = reader.GetString("content"),
                                date = reader.GetString("date"),
                                multimedia = reader.GetString("profile_picture"),
            
                            };
                            result.Add(toAdd);
                        }
                    }
                }
            }
            return result;
        }

        public async Task<Notification> FetchOne(int id)
        {
            Notification notification = null;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = @"
                SELECT notifications.id, notifications.content, notifications.user_id, notifications.source_id, notifications.date, notifications.type
                FROM notifications
                WHERE notifications.id=@Id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            notification = new Notification();
                            notification.id = reader.GetInt32("id");
                            notification.content = reader.GetString("content");
                            notification.user_id = reader.GetInt32("user_id");
                            notification.type = reader.GetString("type");
                            notification.date = reader.GetString("date");
                            notification.source_id = reader.GetInt32("source_id");
                        }
                    }
                }
            }
            return notification;
        }

    }

}

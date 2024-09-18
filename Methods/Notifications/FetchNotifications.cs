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

        public async Task<List<Notification>> Fetch(int userId, int pageNumber)
        {
            if (pageNumber < 0)
            {
                return new List<Notification>();
            }
            int offset = LIMIT * pageNumber;
            List<Notification> result = new List<Notification>();
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = @"
                SELECT notifications.id, notifications.content, notifications.user_id, notifications.source_id, notifications.date, notifications.type, user.name, user.lastname
                FROM notifications
                JOIN user ON user.id = notifications.user_id
                WHERE user_id = @UserId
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
                            Notification toAdd = new Notification
                            {
                                id = reader.GetInt32("id"),
                                content = reader.GetString("content"),
                                user_id = reader.GetInt32("user_id"),
                                type = reader.GetString("type"),
                                date = reader.GetString("date")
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

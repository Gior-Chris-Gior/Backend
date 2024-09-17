namespace Backend.Methods
{
    using Backend.Modules;
    using MySql.Data.MySqlClient;
    using System.Data;
    using System.Threading.Tasks;

    public class FetchNotifications
    {
        private readonly string _connectionString;

        public FetchNotifications(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<List<Notification>> Fetch(int userId, int offset)
        {
            List<Notification> result = new List<Notification>();
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = @"
                SELECT notifications.id, notifications.content, notifications.user_id, notifications.source_id, notifications.date, notifications.type, user.name, user.lastname
                FROM notifications
                WHERE user_id = @UserId
                JOIN user ON user.user_id = notifications.user_id
                OFFSET @Offset
                LIMIT 10";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@Offset", offset);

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
    }

}

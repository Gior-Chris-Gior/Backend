namespace Backend.Methods.Notifications
{
    using Backend.Modules;
    using MySql.Data.MySqlClient;
    using System.Threading.Tasks;

    public class CreateNotification
    {
        private readonly string _connectionString;

        public CreateNotification(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<bool> ExecuteAsync(Notification notification)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = @"
                INSERT INTO notifications (content, user_id, date, type, source_id)
                VALUES (@Content, @UserId, @Date, @Type, @SourceId)";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Content", notification.content);
                    command.Parameters.AddWithValue("@UserId", notification.user_id);
                    string created_at = notification.date is null ? DateTime.Now.ToString() : notification.date;
                    command.Parameters.AddWithValue("@Date", created_at);
                    command.Parameters.AddWithValue("@Type", notification.type);
                    command.Parameters.AddWithValue("@SourceId", notification.source_id);
                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
        }
    }

}

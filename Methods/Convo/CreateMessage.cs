using Backend.Modules;
using MySql.Data.MySqlClient;

namespace Backend.Methods.Convo
{
    public class CreateMessage
    {
        private Message _message;
        private string _connectionString;
        public CreateMessage(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<bool> ExecuteAsync(Message message)
        {

            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                string query = "INSERT INTO messages (sender_id, receiver_id, content, date) " +
                                "VALUES (@senderId, @receiverId, @content, @date)";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@senderId", message.senderId);
                    command.Parameters.AddWithValue("@receiverId", message.receiverId);
                    command.Parameters.AddWithValue("@content", message.content);
                    command.Parameters.AddWithValue("@date", DateTime.Now.ToString());

                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
    }
}




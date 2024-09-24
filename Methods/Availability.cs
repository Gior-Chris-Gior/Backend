using MySql.Data.MySqlClient;
using Backend.Modules;
using System.Drawing.Printing;
using System.Data;
namespace Backend.Methods.Users
{
    public class Availability
    {
        private MySqlConnection _connection;

        private string _connectionString;
        private int LIMIT = 10;

        public Availability(string connectionString)
        {
            _connectionString = connectionString;

        }

        public async Task<bool> Email(string email)
        {
            List<string> registeredEmails = new List<string>();

            _connection = new MySqlConnection(_connectionString);
            await _connection.OpenAsync();
            string sqlQuery = $"SELECT email from user";

            // Create a MySqlCommand object with the query and connection
            using (MySqlCommand command = new MySqlCommand(sqlQuery, _connection))
            {
                // Execute the command and obtain a data reader
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    // Check if the reader has rows
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            registeredEmails.Add(reader.GetString("email"));
                        }
                    }
                }
            }
            if (registeredEmails.Contains(email))
            {
                return false;
            }
            else
            {
                return true;
            }
        }


        public async Task<bool> Feedback(int id, string feedback)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = @"
                INSERT INTO Feedback (feedback_text, issuer_id)
                VALUES (@Feedback, @Issuer)";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Feedback", feedback);
                    command.Parameters.AddWithValue("@Issuer", id);
                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
        }
    }
}


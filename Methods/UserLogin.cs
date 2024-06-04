using MySql.Data.MySqlClient;
using Backend.Modules;
using System.Drawing.Printing;
namespace Backend.Methods
{
    public class UserLogin
    {
        private MySqlConnection _connection;

        private string _connectionString;


        public UserLogin(string connectionString)
        {
            this._connectionString = connectionString;
            Console.WriteLine(this._connectionString);


        }

        public async Task<bool> getUser(int userId)
        {
            try
            {
                this._connection = new MySqlConnection(this._connectionString);
                await this._connection.OpenAsync();
                string sqlQuery = $"SELECT email, password FROM user WHERE id = @userId";

                // Create a MySqlCommand object with the query and connection
                using (MySqlCommand command = new MySqlCommand(sqlQuery, this._connection))
                {
                    // Execute the command and obtain a data reader
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        // Check if the reader has rows
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                string email = reader.IsDBNull(0) ? null : reader.GetString(0);
                                string password = reader.IsDBNull(1) ? null : reader.GetString(1);

                                if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(password))
                                {
                                    return true;
                                }
                               
                            }
                        }
                        else
                        {
                            Console.WriteLine("No rows found.");
                         
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("connection didn't open");
                Console.WriteLine(ex.Message);
                
            }
            Console.WriteLine("error return check structure/design");
            return false;



        }






    }
}

using MySql.Data.MySqlClient;
using Backend.Modules;
using System.Drawing.Printing;
namespace Backend.Methods
{
    public class UserSignUp
    {
        private MySqlConnection _connection;

        private string _connectionString;


        public UserSignUp(string connectionString)
        {
            this._connectionString = connectionString;
            Console.WriteLine(this._connectionString);


        }

        public async Task<bool> AddUser(string email, string password)
        {


            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                Console.WriteLine("Email or password is null or empty.");
                return false;
            }

            try
            {
                this._connection = new MySqlConnection(this._connectionString);
                await this._connection.OpenAsync();
                string sqlQuery = "INSERT INTO user (email, password) VALUES (@Email, @Password)";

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
                                command.Parameters.AddWithValue("@Email", email);
                                command.Parameters.AddWithValue("@Password", password); // Ideally, hash the password before storing

                                // Execute the command
                                int result = await command.ExecuteNonQueryAsync();

                                // If the result is greater than 0, it means a row was inserted
                                return result > 0;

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

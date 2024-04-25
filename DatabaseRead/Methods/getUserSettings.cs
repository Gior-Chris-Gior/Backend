using MySql.Data.MySqlClient;
using MySql.Data;
using DatabaseRead.Modules;
using System.Drawing.Printing;
namespace DatabaseRead.Methods
{
    public class getUserSettings
    {
        private MySqlConnection _connection;

        private string _connectionString;


        public getUserSettings(string connectionString)
        {
            this._connectionString = connectionString;
            Console.WriteLine(this._connectionString);


        }

        public async Task<user?> getUser(int userId)
        {
            try
            {
                this._connection = new MySqlConnection(this._connectionString);
                await this._connection.OpenAsync();
                string sqlQuery = $"SELECT * from user where id = {userId}";

                // Create a MySqlCommand object with the query and connection
                using (MySqlCommand command = new MySqlCommand(sqlQuery, this._connection))
                {
                    // Execute the command and obtain a data reader
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        // Check if the reader has rows
                        if (reader.HasRows)
                        {
                            // Iterate through the rows
                            while (reader.Read())
                            {
                                user user = new user();
                                user.id = reader.GetInt32(0);
                                user.password = reader.GetString(1);
                                user.email = reader.GetString(2);
                                user.phone = reader.GetString(3);
                                user.role = reader.GetInt32(4);
                                user.name = reader.GetString(5);
                                user.lastname = reader.GetString(6);
                                user.dateOfBirth = reader.GetString(7);

                                return user;
                            }
                        }
                        else
                        {
                            Console.WriteLine("No rows found.");
                            return null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("connection didn't open");
                Console.WriteLine(ex.Message);
                return null;
            }
            Console.WriteLine("error return check structure/design");
            return null;



        }






    }
}


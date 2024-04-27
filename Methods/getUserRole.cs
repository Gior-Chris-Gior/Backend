using MySql.Data.MySqlClient;
using MySql.Data;
using Backend.Modules;
using System.Drawing.Printing;
namespace Backend.Methods
{
    public class getUserRole
    {
        private MySqlConnection _connection;

        private string _connectionString;


        public getUserRole(string connectionString)
        {
            this._connectionString = connectionString;
            Console.WriteLine(this._connectionString);


        }

        public async Task<UserRole> getRole(int userId)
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
                            while (reader.Read())
                            {
                                UserRole userRole = new UserRole();
                                userRole.id = userId;
                                userRole.role = reader.GetInt32(4);

                                return userRole;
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
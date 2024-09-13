using MySql.Data.MySqlClient;
using Backend.Modules;
using System.Drawing.Printing;
namespace Backend.Methods
{
    public class getUser
    {
        private MySqlConnection _connection;

        private string _connectionString;


        public getUser(string connectionString)
        {
            this._connectionString = connectionString;
            Console.WriteLine(this._connectionString);


        }

        public async Task<User?> GetUser(int userId)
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
                                User user = new User();
                                user.id = reader.GetInt32(0);
                                user.password = reader.GetString(1);
                                user.email = reader.GetString(2);
                                user.phone = reader.GetString(3);
                                user.role = reader.GetInt32(4);
                                user.name = reader.GetString(5);
                                user.lastname = reader.GetString(6);
                                user.birthdate = reader.GetString(7);
                                user.interests = reader["interests"] != DBNull.Value
                                    ? reader.GetString("interests").Split(',').Select(interests => interests.Trim()).ToList()
                                    : new List<string>();
                                user.profile_description = reader.GetString(9);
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


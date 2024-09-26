using MySql.Data.MySqlClient;
using Backend.Modules;
using System.Drawing.Printing;
using System.Data;
namespace Backend.Methods.Users
{
    public class getUser
    {
        private MySqlConnection _connection;

        private string _connectionString;
        private int LIMIT = 10;

        public getUser(string connectionString)
        {
            _connectionString = connectionString;
            Console.WriteLine(_connectionString);


        }

        /// <summary>
        /// Returns user based on ID
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<User?> GetUser(int userId)
        {
            try
            {
                _connection = new MySqlConnection(_connectionString);
                await _connection.OpenAsync();
                string sqlQuery = $"SELECT * from user where id = @id";

                // Create a MySqlCommand object with the query and connection
                using (MySqlCommand command = new MySqlCommand(sqlQuery, _connection))
                {
                    command.Parameters.AddWithValue("@id", userId);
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
                                user.profile_picture = reader.GetString(10);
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

        public async Task<int> GetRole(long userId)
        {
            int role = 0;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sqlQuery = $"SELECT role FROM user Where id=@Id";

                // Create and configure the MySqlCommand object
                using (var command = new MySqlCommand(sqlQuery, connection))
                {
                    command.Parameters.AddWithValue("Id", userId);
                    // Execute the command and obtain a data reader
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        // Check if the reader has rows
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                role = reader.GetInt32("role");
                            }
                        }
                    }
                }
            }
            return role;
        }
        public async Task<List<User>> GetAllUsersAsync(int pageNumber)
        {
            var users = new List<User>();
            int offset = pageNumber * LIMIT;

            try
            {
                // Initialize the MySQL connection
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string sqlQuery = $"SELECT * FROM user LIMIT {LIMIT} OFFSET {offset}";

                    // Create and configure the MySqlCommand object
                    using (var command = new MySqlCommand(sqlQuery, connection))
                    {
                        // Execute the command and obtain a data reader
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            // Check if the reader has rows
                            if (reader.HasRows)
                            {
                                while (await reader.ReadAsync())
                                {
                                    var user = new User
                                    {
                                        id = reader.GetInt32(0),
                                        password = reader.GetString(1),
                                        email = reader.GetString(2),
                                        phone = reader.GetString(3),
                                        role = reader.GetInt32(4),
                                        name = reader.GetString(5),
                                        lastname = reader.GetString(6),
                                        birthdate = reader.GetString(7),
                                        interests = reader["interests"] != DBNull.Value
                                            ? reader.GetString("interests").Split(',').Select(interest => interest.Trim()).ToList()
                                            : new List<string>(),
                                        profile_description = reader.GetString(9)
                                    };

                                    // Add the user to the list
                                    users.Add(user);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception and return an empty list
                Console.WriteLine("An error occurred: " + ex.Message);
                return users; // Return an empty list in case of error
            }

            return users;
        }






    }
}


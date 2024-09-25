using MySql.Data.MySqlClient;
using Backend.Modules;
using System.Drawing.Printing;
using MySqlX.XDevAPI.Common;
using System.Data;
namespace Backend.Methods.Users
{
    public class UserSearch
    {
        private MySqlConnection _connection;

        private string _connectionString;


        public UserSearch(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<List<object>> Search(string searchTerm)
        {
            try
            {
                _connection = new MySqlConnection(_connectionString);
                await _connection.OpenAsync();
                string sqlQuery = $"SELECT id, fullname AS name, profile_picture AS photo, profile_description AS bio FROM user where fullname LIKE @SearchTerm";
                List<object> results = new List<object>();

                using (MySqlCommand command = new MySqlCommand(sqlQuery, _connection))
                {
                    command.Parameters.AddWithValue("SearchTerm", '%' + searchTerm + '%');

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            object result = new
                            {
                                id = reader.GetInt32("id"),
                                name = reader.GetString("name"),
                                photo = reader.GetString("photo"),
                                bio = reader.GetString("bio")
                            };
                            results.Add(result);
                        }
                    }
                    return results;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("connection didn't open");
                Console.WriteLine(ex.Message);

            }
            Console.WriteLine("error return check structure/design");
            return [];
        }
    }
}
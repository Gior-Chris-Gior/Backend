using MySql.Data.MySqlClient;
using Backend.Modules;
using System.Drawing.Printing;
using System.Globalization;
using JWT.Algorithms;
using JWT;
using JWT.Serializers;
namespace Backend.Methods.Users
{
    public class UserLogin
    {
        private MySqlConnection _connection;

        private string _connectionString;
        private string _secret;

        public UserLogin(string connectionString, string secret)
        {
            _connectionString = connectionString;
            _secret = secret;
        }

        public async Task<(string, int, int)> getUser(Credentials creds)
        {
            try
            {
                _connection = new MySqlConnection(_connectionString);
                await _connection.OpenAsync();
                string sqlQuery = $"SELECT id, role FROM user WHERE email = \"{creds.email}\" AND password = \"{creds.password}\"";

                using (MySqlCommand command = new MySqlCommand(sqlQuery, _connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        // If a row is found, then the credentials are correct
                        if (reader.HasRows)
                        {
                            reader.Read();
                            int id = reader.GetInt32(0);
                            int role = reader.GetInt32(1);

                            // Generate JWT
                            var payload = new Dictionary<string, object>
                            {
                                { "id", id },
                                { "exp", DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 3600 },
                                { "admin", role }
                            };

                            IJwtAlgorithm algorithm = new HMACSHA256Algorithm();
                            IJsonSerializer serializer = new JsonNetSerializer();
                            IBase64UrlEncoder urlEncoder = new JwtBase64UrlEncoder();
                            IJwtEncoder encoder = new JwtEncoder(algorithm, serializer, urlEncoder);
                            return (encoder.Encode(payload, _secret), role, id);
                        }
                        // Wrong credentials
                        return ("", -1, -1);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return ("", -1, -1);
            }
        }
    }
}

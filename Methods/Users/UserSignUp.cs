using MySql.Data.MySqlClient;
using Backend.Modules;
using System.Drawing.Printing;
namespace Backend.Methods.Users
{
    public class UserSignUp
    {
        private MySqlConnection _connection;

        private string _connectionString;


        public UserSignUp(string connectionString)
        {
            _connectionString = connectionString;
            Console.WriteLine(_connectionString);


        }

        public async Task<bool> user(User u)
        {



            try
            {

                _connection = new MySqlConnection(_connectionString);
                await _connection.OpenAsync();
                string interestsString = string.Join(",", u.interests);
                string sqlQuery = "INSERT INTO user (name, lastname, phone, email, password, role, birthdate, interests, profile_description, profile_picture, fullname) VALUES (@Name, @LastName, @Phone, @Email, @Password, @Role, @Birthdate, @Interests, @Profile_Description, @Profile_Picture, @FullName)";
                using (MySqlCommand command = new MySqlCommand(sqlQuery, _connection))
                {

                    command.Parameters.AddWithValue("@Name", u.name);
                    command.Parameters.AddWithValue("@LastName", u.lastname);
                    command.Parameters.AddWithValue("@Phone", u.phone);
                    command.Parameters.AddWithValue("@Email", u.email);
                    command.Parameters.AddWithValue("@Password", u.password);
                    command.Parameters.AddWithValue("@Role", u.role);
                    command.Parameters.AddWithValue("@Birthdate", u.birthdate);
                    command.Parameters.AddWithValue("@Interests", interestsString);
                    command.Parameters.AddWithValue("@Profile_Description", u.profile_description);
                    command.Parameters.AddWithValue("@Profile_Picture", u.profile_picture);
                    command.Parameters.AddWithValue("@FullName", u.name + " " + u.lastname);

                    int result = await command.ExecuteNonQueryAsync();


                    return result > 0;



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
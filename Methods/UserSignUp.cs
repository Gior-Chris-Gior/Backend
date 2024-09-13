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

        public async Task<bool> user(User u)
        {



            try
            {

                this._connection = new MySqlConnection(this._connectionString);
                await this._connection.OpenAsync();
                string interestsString = string.Join(",", u.interests);
                string sqlQuery = "INSERT INTO user (name, lastname, phone, email, password, role, birthdate, interests, profile_description) VALUES (@Name, @LastName, @Phone, @Email, @Password, @Role, @Birthdate, @Interests, @Profile_Description)";
                using (MySqlCommand command = new MySqlCommand(sqlQuery, this._connection))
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
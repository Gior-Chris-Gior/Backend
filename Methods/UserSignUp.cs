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
                string sqlQuery = "INSERT INTO user (id, name, lastname, phone, email, password, dateOfBirth, intersts) VALUES (@id, @Name, @LastName, @Phone, @Email, @Passwo, @DateOfBirth, @intersts";

                // Create a MySqlCommand object with the query and connection
                using (MySqlCommand command = new MySqlCommand(sqlQuery, this._connection))
                {
                    command.Parameters.AddWithValue("@id", u.id);
                    command.Parameters.AddWithValue("@Name", u.name);
                    command.Parameters.AddWithValue("@LastName", u.lastname);
                    command.Parameters.AddWithValue("@Phone", u.phone);
                    command.Parameters.AddWithValue("@Email", u.email);
                    command.Parameters.AddWithValue("@Password", u.password);
                    command.Parameters.AddWithValue("@DateOfBirth", u.dateOfBirth);
                    command.Parameters.AddWithValue("@Interests", u.interests);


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
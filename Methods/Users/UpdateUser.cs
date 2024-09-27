namespace Backend.Methods.Users
{
    using Backend.Modules;
    using MySql.Data.MySqlClient;
    using System.Threading.Tasks;

    public class UpdateUser
    {
        private readonly string _connectionString;

        public UpdateUser(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<bool> ExecuteAsync(User user)
        {
            string interetsString = string.Join(",", user.interests);

            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = @"
               UPDATE user
                SET name = @Name, lastname = @Lastname,
                    interests = @Interests, profile_description = @Profile_description,
                    profile_picture = @Profile_picture, birthdate = @Birthdate,
                    role = @Role, password = @Password, phone = @Phone
                WHERE id = @Id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", user.id);                           
                    command.Parameters.AddWithValue("@Name", user.name);                      
                    command.Parameters.AddWithValue("@Lastname", user.lastname);              
                    command.Parameters.AddWithValue("@Interests", user.interests);             
                    command.Parameters.AddWithValue("@Profile_description", user.profile_description); 
                    command.Parameters.AddWithValue("@Profile_picture", user.profile_picture); 
                    command.Parameters.AddWithValue("@Birthdate", user.birthdate);             
                    command.Parameters.AddWithValue("@Role", user.role);                       
                    command.Parameters.AddWithValue("@Password", user.password);               
                    command.Parameters.AddWithValue("@Phone", user.phone);                     


                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }




        }
    }


}

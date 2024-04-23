using MySql.Data.MySqlClient;
using MySql.Data;
using DatabaseRead.Modules;
using System.Drawing.Printing;
namespace DatabaseRead.Methods
{
    public class getUserProfile
    {
        private MySqlConnection _connection;

        private string _connectionString;


        public getUserProfile(string connectionString)
        {
            this._connectionString = connectionString;
            Console.WriteLine(this._connectionString);
    

        }


        


        public async Task<userProfile> getProfile(int userId)
        {

            
            try
            {
                this._connection= new MySqlConnection(this._connectionString);
                await this._connection.OpenAsync();
                string sqlQuery = $"SELECT * from profile where profile.user_id = {userId}";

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

                                userProfile userProfile = new userProfile();
                                userProfile.profileDescription = reader.GetString(0);
                                userProfile.studies = reader.GetString(1);
                                userProfile.experience = reader.GetString(2);
                                userProfile.userId = reader.GetInt32(3);
                                return userProfile;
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


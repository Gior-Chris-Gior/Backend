using DatabaseCommunication.Interfaces;
using MySql.Data.MySqlClient;
using System.Data;


namespace DatabaseCommunication.Methods
{
    public class DatabaseConnectService : IDatabaseConnectService
    {
        private MySqlConnection _connection;

        private string _connectionString;

        //public DatabaseConnectService(IConfiguration configuration)
        //{
        //    _connectionString = configuration.GetConnectionString("DefaultConnection");
        //    _connection = new MySqlConnection(_connectionString);
        //}

        /// <summary>
        /// First Constructor, uses 1 param
        /// </summary>
        /// <param name="connectionString"></param>
        public DatabaseConnectService(string connectionString)
        {
            this._connectionString = connectionString;
        }
        
        /// <summary>
        /// Second Constructor, uses multiple params
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <param name="hostname"></param>
        /// <param name="port"></param>
        public DatabaseConnectService(string username, string password, string hostname, string port)
        {
            string connectString = $"server={hostname};uid={username};pwd={password};database=mydb";
            this._connectionString = connectString;
        }




        public async Task<MySqlConnection> OpenConnection()
        {





            try
            {
                this._connection = new MySqlConnection(_connectionString);
                await this._connection.OpenAsync();
                return this._connection;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return null;
            }
        }
          

         
        

        public async Task<bool> CloseConnection()
        {
            try
            {
                this._connection = new MySqlConnection(_connectionString);
                await this._connection.CloseAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }

    }
}


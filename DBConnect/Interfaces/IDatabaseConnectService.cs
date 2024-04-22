using MySql.Data.MySqlClient;

namespace DatabaseCommunication.Interfaces
{
    public interface IDatabaseConnectService
    {
     
        public Task<MySqlConnection> OpenConnection();

        public Task<bool> CloseConnection();
        
    }
}

using MySql.Data;
namespace DatabaseRead.Modules
{
    public class user
    {
        public int id;
        public string password;
        public string email;
        public string phone;
        public int role;
        public string name;
        public string lastname;
        public MySql.Data.Types.MySqlDateTime dateOfBirth;
    }
}

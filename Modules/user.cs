using MySql.Data;
namespace Backend.Modules
{
    public class User
    {
        public int id;
        public string password;
        public string email;
        public string phone;
        public int role;
        public string name;
        public string lastname;
        public string birthdate;
        public List <string> interests;
        public string profile_description;
    }
}

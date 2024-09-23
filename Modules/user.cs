using MySql.Data;
namespace Backend.Modules
{
    public class User
    {
        public int id { get; set; }
        public string password { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public int role { get; set; }
        public string name { get; set; }
        public string lastname { get; set; }
        public string birthdate { get; set; }
        public List <string> interests { get; set; }
        public string profile_description { get; set; }
        public string profile_picture { get; set; }
    }
}

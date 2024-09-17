namespace Backend.Modules
{
    public class Notification
    {
        public int id { get; set; }
        public int user_id { get; set; }
        public int source_id { get; set; }
        public string type { get; set; }
        public string content { get; set; }
        public string? date { get; set; }
    }
}

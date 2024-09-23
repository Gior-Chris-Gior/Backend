namespace Backend.Modules
{
    public class Job 
    {
        public int Id { get; set; }
        public string Position { get; set; }
        public int IssuerId { get; set; }
        public string? Issuer { get; set; }
        public string Description { get; set; }
        public string Multimedia { get; set; }
        public List<string> Topics { get; set; } = new List<string>();
        public int ApplyCount { get; set; }
        public string? Created_at { get; set; }

    }
}

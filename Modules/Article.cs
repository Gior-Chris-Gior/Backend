using System.ComponentModel.DataAnnotations;

namespace Backend.Modules
{
    public class Article
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int AuthorId { get; set; }
        public string Description { get; set; }
        public string Multimedia { get; set; }
        public List<string> Topics { get; set; } = new List<string>();
        public List<Comment> Comments { get; set; } = new List<Comment>();
        public int Likes { get; set; }
        public string? Created_at { get; set; }

    }
}


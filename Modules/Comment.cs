namespace Backend.Modules
{
    public class Comment
    {
        public int Id { get; set; }
        public int ArticleId { get; set; }
        public int CommentorId { get; set; }
        public string? CommentorName { get; set; }
        public string CommentText { get; set; }
        public string? created_at { get; set; }
    }
}

namespace Backend.Modules
{
    public class Comment
    {
        public int ArticleId { get; set; }
        public int CommentId { get; set; }
        public int CommentorId { get; set; }
        public DateTime Date { get; set; }
        public string CommentText { get; set; }
    }
}

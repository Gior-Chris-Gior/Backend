namespace Backend.Modules
{
    public class ConvoInfo
    {
        public int Id { get; set; }
        public int OtherUserId { get; set; }
        public string LastMessage { get; set; }
        public string OtherUserFullName { get; set; }
        public string OtherUserProfilePicture { get; set; }
        public bool SentByCaller { get; set; }
        public string Date { get; set; }
    }
}

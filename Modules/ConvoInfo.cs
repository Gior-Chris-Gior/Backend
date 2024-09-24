namespace Backend.Modules
{
    public class ConvoInfo
    {
        public int OtherUserId { get; set; }
        public string LastMessage { get; set; }
        public string SenderName { get; set; }
        public string ReceiverName { get; set; }
        public int LastSenderId { get; set; }
        public string OtherProfPic { get; set; }
    }
}

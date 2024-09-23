
namespace Backend.Modules
{
	public class Message
	{
        public int id { get; set; }
        public int senderId { get; set; }
        public string SenderName { get; set; }
        public string? ReceiverName { get; set; }
		public int receiverId {  get; set; }
		public string? content {  get; set; }
		public string? date {  get; set; }
	}
}

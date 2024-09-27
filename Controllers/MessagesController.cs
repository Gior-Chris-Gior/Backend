using Backend.Interfaces;
using Backend.Methods.Convo;
using Backend.Methods.Notifications;
using Backend.Modules;
using Google.Protobuf;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text.Json.Nodes;
using static Backend.Methods.Convo.GetMessage;
namespace Backend.Controllers
{

	/// <summary>
	/// GENERAL NOTE: USER ID ASSCOSIATING SENDER AND RECIEVER ID SHOULD ALWAYS BE EXISTENT, ERROR ELSEWHEN
	/// </summary>
    [ApiController]
	[Route("/api/messages")]
	public class MessagesController : ControllerBase
	{

		private IApplicationConfiguration appConfig;
		private string connectionString;
		private readonly GetMessage _convoService;
		private readonly CreateMessage _mssgService;
		private readonly DeleteMessage _mssgDeleteService;
        private readonly NotisLogService _notService;

        public MessagesController(IApplicationConfiguration appConfig)
		{
			this.appConfig = appConfig;
			connectionString = this.appConfig.connectionString;
			_convoService = new GetMessage(this.connectionString);
			_mssgService = new CreateMessage(this.connectionString);
            _notService = new NotisLogService(this.connectionString);
        }

		[HttpGet("fetch/last/{senderId}/{receiverId}")]
		public async Task<IActionResult> GetMessage(int senderId, int receiverId)
		{
	
			Message response1 = await _convoService.GetLastMessage(senderId, receiverId);

			if (response1 != null)
			{
                Console.WriteLine(response1.content);
                return Ok(JsonConvert.SerializeObject(response1));
			}
			else
			{
				return NotFound($"No message was found");
			}
		}

		[HttpGet("fetch/conversation/{member1}/{member2}/{pageNumber}")]
		public async Task<IActionResult> getConveersation(int member1, int member2, int pageNumber)
		{
            if (pageNumber < 0)
            {
                return BadRequest("Page number can't be < 0");
            }
            List<Message> messages = [];
            int pages = 0;
			(messages, pages) = await _convoService.GetConversation(member1, member2, pageNumber);

			return Ok(new { pages = pages, messages = messages });
		}
		/// <summary>
		/// REQUIRES EXISTING MEMBERS ID
		/// </summary>
		/// <param name="jsonMessage"></param>
		/// <returns></returns>
        [HttpPost("create")]
        public async Task<IActionResult> PostMessage(JsonObject? jsonMessage)
        {
            Message message = JsonConvert.DeserializeObject<Message>(jsonMessage.ToString());

            var respone = await _mssgService.ExecuteAsync(message);
            if (respone)
            {
                bool? result = await _notService.MessageNotification(message.senderId, message.receiverId, message.content);
                return Ok("message uploaded successfully!");
            }
            else
            {
                return BadRequest("message uplaod failed");
            }


        }

		[HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteMessageById(int id)
        {
            bool result = await _mssgDeleteService.ExecuteAsync(id);
            if (result)
            {
                return Ok("Deleted successfuly");
            }
            return NotFound($"Message with id:{id} wasn't found or deletion failed");
        }

		[HttpGet("info/{id}")]
        public async Task<IActionResult> GetInfo(int id)
        {
            List<ConvoInfo> response = new List<ConvoInfo>();
            response = await _convoService.GetUsersWithLastMessages(id);
            if (response is not null)
            {
                return Ok(response);
            }
            return BadRequest("[INTERNAL ERROR]");
        }

    }
}

using Backend.Interfaces;
using Backend.Methods;
using Backend.Modules;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
namespace Backend.Controllers
{


	[ApiController]
	[Route("/api/conversation")]
	public class Conversation : ControllerBase
	{

		private IApplicationConfiguration appConfig;
		private string connectionString;

		public Conversation(IApplicationConfiguration appConfig)
		{
			this.appConfig = appConfig;
			connectionString = this.appConfig.ConnectionString;
		}

		[HttpGet("getMessage/{senderId}/{receiverId}")]
		public async Task<IActionResult> GetMessage(int senderId, int receiverId)
		{
			Message messageToReturn = new Message();
			GetConvo request = new GetConvo(this.connectionString);
			messageToReturn = await request.GetLastMessage(senderId, receiverId);

			if (messageToReturn != null)
			{
				return Ok(JsonConvert.SerializeObject(messageToReturn));
			}
			else
			{
				return NotFound(JsonConvert.SerializeObject(null));
			}
		}


		[HttpGet("getConvo/{senderId}/{receiverId}/{count}")]
		public async Task<IActionResult> getConveersation(int senderId, int receiverId, int count)
		{
			List<Message>? messages = new List<Message>();
			GetConvo request = new GetConvo(this.connectionString);
			messages = await request.GetConversation(senderId, receiverId, count);

			if (messages != null)
			{
				return Ok(JsonConvert.SerializeObject(messages));
			}
			else
			{
				return BadRequest(null);
			}
		}
	}
}

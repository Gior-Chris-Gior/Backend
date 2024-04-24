using DatabaseRead.Methods;
using DatabaseRead.Modules;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
namespace DatabaseRead.Controllers
{
	[ApiController]
	[Route("/getMessage")]
	public class GetMessageController : ControllerBase
	{
		[HttpGet]
		public async Task<IActionResult> GetMessage(string connectionString, int userId, int userId1)
		{
			Message messageToReturn = new Message();
			GetConvo request = new GetConvo(connectionString);
			messageToReturn = await request.GetLastMessage(userId, userId1);
			if (messageToReturn != null)
			{
				return Ok(JsonConvert.SerializeObject(messageToReturn));
			}
			else
			{
				return BadRequest(null);
			}
		}
	}
	[ApiController]
	[Route("/getConversation")]
	public class getConversationController : ControllerBase
	{
		[HttpGet]
		public async Task<IActionResult> getConveersation(string connectionString, int userId, int userId1, int count)
		{
			List<Message> messages = new List<Message>();
			GetConvo request = new GetConvo(connectionString);
			messages = await request.GetConversation(userId, userId1, count);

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

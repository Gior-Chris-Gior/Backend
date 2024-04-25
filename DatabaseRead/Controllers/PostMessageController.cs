using DatabaseRead.Methods;
using DatabaseRead.Modules;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text.Json.Nodes;
namespace DatabaseRead.Controllers
{

	[ApiController]
	[Route("/postMessage")]
	public class PostMessageController : ControllerBase
	{
		[HttpPost]
		public async Task<IActionResult> PostMessage(string connectionString, JsonObject? jsonMessage)
		{
			Message message = JsonConvert.DeserializeObject<Message>(jsonMessage.ToString());
			Console.Write(message + "\n\n\n\n");
			PostMessageMethod request = new PostMessageMethod(connectionString, message);
			var respone = await request.PostMessage();
			if (respone == "done")
			{
				return Ok(respone);
			}
			else
			{
				return BadRequest(respone);
			}


		}
	}

}

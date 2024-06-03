using Backend.Interfaces;
using Backend.Methods;
using Backend.Modules;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text.Json.Nodes;
namespace Backend.Controllers
{

	[ApiController]
	[Route("/postMessage")]
	public class PostMessageController : ControllerBase
	{
		private IApplicationConfiguration appConfig;
		private string connectionString;

		public PostMessageController(IApplicationConfiguration appConfig)
		{
			this.appConfig = appConfig;
			connectionString = this.appConfig.ConnectionString;
		}
		[HttpPost]
		public async Task<IActionResult> PostMessage(JsonObject? jsonMessage)
		{
			Message message = JsonConvert.DeserializeObject<Message>(jsonMessage.ToString());
			Console.Write(message + "\n\n\n\n");
			PostMessageMethod request = new PostMessageMethod(this.connectionString, message);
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

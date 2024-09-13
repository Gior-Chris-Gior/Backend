using Backend.Interfaces;
using Backend.Methods;
using Backend.Modules;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text.Json.Nodes;
namespace Backend.Controllers
{
	[ApiController]
	[Route("/UserLogin")]
	public class UserLoginController : ControllerBase
	{
		private string connectionString;
		private string encoderSecret;

		public UserLoginController(IApplicationConfiguration appConfig)
		{
			connectionString = appConfig.connectionString;
			encoderSecret = appConfig.encoderSecret;
		}
		[HttpPost]
		public async Task<IActionResult> UserLogin(JsonObject? credentials)
		{
			var request = new UserLogin(this.connectionString, this.encoderSecret);
			if (credentials == null) return Unauthorized("");
			Credentials creds = JsonConvert.DeserializeObject<Credentials>(credentials.ToString());

			string token = await request.getUser(creds);

			if (token != "")
			{
				return Ok(token);
			}
			else
			{
				return Unauthorized(token);
			}
		}
	}
}

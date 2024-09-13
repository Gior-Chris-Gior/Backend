using Backend.Interfaces;
using Backend.Methods;
using Backend.Modules;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text.Json.Nodes;
namespace Backend.Controllers
{
	[ApiController]
	[Route("/api/user")]
	public class UserLoginController : ControllerBase
	{
		private string connectionString;
		private string encoderSecret;

		public UserLoginController(IApplicationConfiguration appConfig)
		{
			connectionString = appConfig.connectionString;
			encoderSecret = appConfig.encoderSecret;
		}
		[HttpPost("login")]
		public async Task<IActionResult> UserLogin(JsonObject? credentials)
		{
			var request = new UserLogin(this.connectionString, this.encoderSecret);
			if (credentials is null) return Unauthorized("Please fill in Credentials");
			Credentials creds = JsonConvert.DeserializeObject<Credentials>(credentials.ToString());

			(string token, int role) = await request.getUser(creds);

			if (token != "")
			{
				return Ok(new { token = token, role = role });
			}
			else
			{
				return Unauthorized("Not authorized. Wrong PW or Email");
			}
		}
	}
}

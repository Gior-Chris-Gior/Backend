using Backend.Interfaces;
using Backend.Methods;
using Backend.Modules;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
namespace Backend.Controllers
{
	[ApiController]
	[Route("/getUserSettings")]
	public class getUserSettingsController : ControllerBase
	{
		private IApplicationConfiguration appConfig;
		private string connectionString;

		public getUserSettingsController(IApplicationConfiguration appConfig)
		{
			this.appConfig = appConfig;
			connectionString = this.appConfig.ConnectionString;
		}
		[HttpGet]
		public async Task<IActionResult> getUserSettings(int userId)
		{
			User userToReturn = new User();
			getUserSettings request = new getUserSettings(connectionString);
			userToReturn = await request.getUser(userId);
			if (userToReturn != null)
			{
				return Ok(JsonConvert.SerializeObject(userToReturn));
			}
			else
			{
				return BadRequest(null);
			}
		}
	}
}

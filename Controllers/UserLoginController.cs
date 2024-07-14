using Backend.Interfaces;
using Backend.Methods;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
namespace Backend.Controllers
{
	[ApiController]
	[Route("/UserLogin")]
	public class UserLoginController : ControllerBase
	{
		private string connectionString;

		public UserLoginController(IApplicationConfiguration appConfig)
		{
			connectionString = appConfig.connectionString;
		}
		[HttpGet]
		public async Task<IActionResult> UserLogin(int userId)
		{
			var UserLogin = new UserLogin(this.connectionString);
			bool userExists = await UserLogin.getUser(userId);

			if (userExists)
			{
				return Ok(JsonConvert.SerializeObject(userExists));
			}
			else
			{
				return BadRequest(null);
			}
		}
	}
}

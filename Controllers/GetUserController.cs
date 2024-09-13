using Backend.Interfaces;
using Backend.Methods;
using Backend.Modules;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
namespace Backend.Controllers
{
	[ApiController]
	[Route("/GetUser")]
	public class GetUserController : ControllerBase
	{
		private IApplicationConfiguration appConfig;
		private string connectionString;

		public GetUserController(IApplicationConfiguration appConfig)
		{
			this.appConfig = appConfig;
			connectionString = this.appConfig.ConnectionString;
		}
		[HttpGet]
		public async Task<IActionResult> GetUser(int userId)
		{
			User userToReturn = new User();
			getUser request = new getUser(connectionString);
			userToReturn = await request.GetUser(userId);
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

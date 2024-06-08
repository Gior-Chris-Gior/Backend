using Backend.Interfaces;
using Backend.Methods;
using Backend.Modules;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
namespace Backend.Controllers
{
	[ApiController]
	[Route("/getUserProfile")]
	public class getUserProfileController : ControllerBase
	{
		//private IApplicationConfiguration appConfig;
		private string connectionString;

		public getUserProfileController(IApplicationConfiguration appConfig)
		{
			//appConfig = appConfig;
			connectionString = appConfig.ConnectionString;

		}

		[HttpGet]
		public async Task<IActionResult> GetUserProfile(int userId)
		{
			UserProfile profileToReturn = new UserProfile();
			getUserProfile request = new getUserProfile(this.connectionString);
			profileToReturn = await request.getProfile(userId);
			if (profileToReturn != null)
			{
				return Ok(JsonConvert.SerializeObject(profileToReturn));
			}
			else
			{
				return BadRequest(null);
			}
		}
	}
}

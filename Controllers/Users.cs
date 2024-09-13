using Backend.Interfaces;
using Backend.Methods;
using Backend.Modules;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Threading.RateLimiting;
namespace Backend.Controllers
{
	[ApiController]
	[Route("/api/users")]
	public class Users : ControllerBase
	{
		private IApplicationConfiguration appConfig;
		private string connectionString;

		public Users(IApplicationConfiguration appConfig)
		{
			this.appConfig = appConfig;
			connectionString = this.appConfig.ConnectionString;
		}
		[HttpGet("user/{userId}")]
		public async Task<IActionResult> GetUser(int userId)
		{
			var userToReturn = new User();
			getUser request = new getUser(connectionString);
			userToReturn = await request.GetUser(userId);
			if (userToReturn != null)
			{
				return Ok(JsonConvert.SerializeObject(userToReturn));
			}
			else
			{
				return BadRequest("user not found");
			}
		}


        [HttpGet("allUsers/{limit}/{pageNumber}")]
        public async Task<IActionResult> GetAllUsers(int limit, int pageNumber)
        {
            List<User> users = new List<User>();
            getUser request = new getUser(connectionString);
            users = await request.GetAllUsersAsync(limit, pageNumber);
            if (users != null)
            {
                return Ok(JsonConvert.SerializeObject(users));
            }
            else
            {
                return BadRequest("user not found");
            }
        }
    }
}

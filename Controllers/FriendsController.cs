using Backend.Interfaces;
using Backend.Methods;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
namespace Backend.Controllers
{
	[ApiController]
	[Route("/getUserProfile")]
	public class FriendsController : ControllerBase
	{
		//private IApplicationConfiguration appConfig;
		private string connectionString;

		public FriendsController(IApplicationConfiguration appConfig)
		{
			//appConfig = appConfig;
			connectionString = appConfig.ConnectionString;
		}

		[HttpGet]
		public async Task<IActionResult> UsersFriends(int id)
		{
			List<int> friendsList = new List<int>();
			Friends request = new Friends(this.connectionString);
			friendsList = await request.FriendsList(id);
			if (friendsList != null)
			{
				if (friendsList.Count > 1)
				{
					return Ok(JsonConvert.SerializeObject(friendsList));
				}
				else if (friendsList.Count == 1 && friendsList.Contains(000000))
				{
					return NotFound(JsonConvert.SerializeObject("user has no friends"));
				}
				else
				{
					return NotFound(JsonConvert.SerializeObject("List returned empty but no null, length is 0, error?"));
				}
			}
			else
			{
				return BadRequest(null);
			}
		}
	}
}

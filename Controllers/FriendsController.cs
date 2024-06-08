using Backend.Interfaces;
using Backend.Methods;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
namespace Backend.Controllers
{
	[ApiController]
	[Route("/friendsWithBenefits/[controller]")]
	public class FriendsController : ControllerBase
	{
		//private IApplicationConfiguration appConfig;
		private string connectionString;
		private Friends service;

		public FriendsController(IApplicationConfiguration appConfig)
		{
			//appConfig = appConfig;
			this.connectionString = appConfig.ConnectionString;
			service = new Friends(this.connectionString);
		}

		[HttpGet("/userFriends")]
		public async Task<IActionResult> UsersFriends(int id)
		{
			List<int> friendsList = new List<int>();
			friendsList = await service.FriendsList(id);
			if (friendsList != null)
			{
				if (friendsList.Count == 0)
				{

					return NotFound(JsonConvert.SerializeObject("user has no friends"));
				}
				else if (friendsList.Count >= 1)
				{
					return Ok(JsonConvert.SerializeObject(friendsList));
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


		[HttpGet("/pendingRequest")]
		public async Task<IActionResult> PendingRequests(int id)
		{
			List<int> rquestList = new List<int>();
			rquestList = await service.PendingFriendRequests(id);
			if (rquestList != null)
			{
				if (rquestList.Count > 1)
				{
					return Ok(JsonConvert.SerializeObject(rquestList));
				}
				else if (rquestList.Count == 1 && rquestList.Contains(000000))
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


		[HttpGet("/sentRequests")]
		public async Task<IActionResult> SentRequests(int id)
		{
			List<int> rquestList = new List<int>();
			rquestList = await service.SentFriendRequests(id);
			if (rquestList != null)
			{
				if (rquestList.Count > 1)
				{
					return Ok(JsonConvert.SerializeObject(rquestList));
				}
				else if (rquestList.Count == 1 && rquestList.Contains(000000))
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

		[HttpPost("/handleRequest")]
		public async Task<IActionResult> HandleRequest(int id, int id1, bool handle)
		{
			int response = await service.HandleRequest(id, id1, handle);
			if (response == 2)
			{
				return BadRequest("internal error");
			}
			else if (response == 1)
			{
				return NotFound("failed to affect any rows");
			}
			else if (response == 1)
			{
				return Ok(handle);

			}
			else { return BadRequest("something went terribly wrong"); }
		}

		[HttpPost("/sendRequest")]
		public async Task<IActionResult> SendRequest(int id, int id1)
		{
			int response = await service.SendFriendRequest(id, id1);
			if (response == 2)
			{
				return Ok("already sent");
			}
			else if (response == 1)
			{
				return Ok();
			}
			else // ==3
			{
				return BadRequest("ids not found");
			}
		}
	}
}

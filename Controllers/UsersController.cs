using Backend.Interfaces;
using Backend.Methods;
using Backend.Methods.Users;
using Backend.Modules;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text.Json.Nodes;
using System.Threading.RateLimiting;
namespace Backend.Controllers
{
    [ApiController]
	[Route("/api/users")]
	public class UsersController : ControllerBase
	{
		private IApplicationConfiguration appConfig;
		private string connectionString;
        private readonly UserSignUp _signupService;
        private readonly getUser _getUserService;
        private readonly UserLogin _userLoginService;
        private readonly UserSearch _userSearchService;
        private string encoderSecret;
        private readonly UpdateUser _updateUserService;
        private readonly ModeratorSpecial _special_yam_yam_FWKIAAAA;

        public UsersController(IApplicationConfiguration appConfig)
		{
			this.appConfig = appConfig;
            encoderSecret = appConfig.encoderSecret;
            connectionString = this.appConfig.connectionString;
            _signupService = new UserSignUp(connectionString);
            _getUserService = new getUser(connectionString);
            _userLoginService = new UserLogin(connectionString, this.encoderSecret);
            _userSearchService = new UserSearch(connectionString);
            _updateUserService = new UpdateUser(connectionString);
            _special_yam_yam_FWKIAAAA =new ModeratorSpecial(connectionString);
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsersCount()
        {
            return Ok(await _special_yam_yam_FWKIAAAA.GetUsersCountAsync());
        }

        [HttpPost("SignUp")]
        public async Task<IActionResult> SignUp(JsonObject jsonuser)
        {
            if (jsonuser == null)
            {
                return BadRequest("Invalid JSON data");
            }


            var user = JsonConvert.DeserializeObject<User>(jsonuser.ToString());

            // Check if the deserialization returned a valid object
            if (jsonuser == null)
            {
                return BadRequest("Wrong data provided");
            }

            // If deserialization is successful, return a success response (e.g., 200 OK)
            bool flag = await _signupService.user(user);
            if (flag)
            {
                return Ok("sign up successfull");
            }
            else
            {
                return BadRequest("sign up failed");
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> UserLogin(JsonObject? credentials)
        {
            if (credentials is null) return Unauthorized("Please fill in Credentials");
            Credentials creds = JsonConvert.DeserializeObject<Credentials>(credentials.ToString());

            (string token, int role, int id) = await _userLoginService.getUser(creds);

            if (token != "")
            {
                return Ok(new { token = token, role = role, id = id });
            }
            else
            {
                return Unauthorized(new { error = "Not authorized. Wrong PW or Email" });
            }
        }


        [HttpGet("user/{userId}")]
		public async Task<IActionResult> GetUser(int userId)
		{
			var userToReturn = new User();
			userToReturn = await _getUserService.GetUser(userId);
			if (userToReturn != null)
			{
				return Ok(JsonConvert.SerializeObject(userToReturn));
			}
			else
			{
				return BadRequest("user not found");
			}
		}


        [HttpGet("allUsers/{pageNumber}")]
        public async Task<IActionResult> GetAllUsers(int pageNumber)
        {
            List<User> users = new List<User>();
            users = await _getUserService.GetAllUsersAsync(pageNumber);
            if (users != null)
            {
                return Ok(JsonConvert.SerializeObject(users));
            }
            else
            {
                return BadRequest("user not found");
            }
        }

        [HttpGet("search/{searchTerm}")]
        public async Task<IActionResult> SearchUser(string? searchTerm)
        {
            List<object> results = new List<object>();
            results = await _userSearchService.Search(searchTerm);
            return Ok(new { results = results });
        }

        [HttpGet("search")]
        public IActionResult EmptyTermPlaceholder()
        {
            return Ok(new { results = new List<object>() });
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateUser(JsonObject jsonuser)
        {
            if (jsonuser == null)
            {
                return BadRequest("Invalid JSON data");
            }

            var userToUpdate = JsonConvert.DeserializeObject<User>(jsonuser.ToString());

            
            if (userToUpdate == null)
            {
                return BadRequest("Invalid user data");
            }

           
            bool isUpdated = await _updateUserService.ExecuteAsync(userToUpdate);

            if (isUpdated)
            {
                return Ok("User updated successfully");
            }
            else
            {
                return BadRequest("User update failed");
            }
        }

    }
}

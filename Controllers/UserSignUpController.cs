using Backend.Interfaces;
using Backend.Methods;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace Backend.Controllers
{
    [ApiController]
    [Route("/UserSignUp")]
    public class UserSignUpController : ControllerBase
    {
        private readonly IApplicationConfiguration appConfig;
        private readonly string connectionString;

        public UserSignUpController(IApplicationConfiguration appConfig)
        {
            this.appConfig = appConfig;
            this.connectionString = this.appConfig.ConnectionString;
        }

        [HttpPost]
        public async Task<IActionResult> SignUp([FromBody] UserSignUpRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest("Invalid user details.");
            }

            var userSignUp = new UserSignUp(this.connectionString);
            bool userCreated = await userSignUp.AddUser(request.Email, request.Password);

            if (userCreated)
            {
                return Ok(JsonConvert.SerializeObject(new { message = "User created successfully." }));
            }
            else
            {
                return BadRequest(JsonConvert.SerializeObject(new { message = "Failed to create user." }));
            }
        }
    }

    public class UserSignUpRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}

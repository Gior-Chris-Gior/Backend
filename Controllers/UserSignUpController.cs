using Backend.Interfaces;
using Backend.Methods;
using Backend.Modules;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Org.BouncyCastle.Security;
using System.Text.Json.Nodes;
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
        public async Task<IActionResult> SignUp([FromBody] JsonObject? jsonuser)
        {
            if (jsonuser == null)
            {
                return BadRequest("Invalid JSON data");
            }

            try
            {
                // Deserialize the JSON into the Newuser object
                User user = JsonConvert.DeserializeObject<User>(jsonuser.ToString());

                // Check if the deserialization returned a valid object
                if (user == null)
                {
                    return BadRequest("Deserialization failed");
                }

                // If deserialization is successful, return a success response (e.g., 200 OK)
                return Ok("Deserialization successful");
            }
            catch (JsonException ex) // Catch deserialization exceptions
            {
                // Return a bad request response with the exception message
                return BadRequest($"Deserialization error: {ex.Message}");
            }


        }

        [HttpPost]
        public async Task<IActionResult> SignUpManually(int id, string name, string pw, string em, string ph, int rl, string lastname, string bd, List<string> topics)
        { 
            User u1 = new User();
            u1.id = id;
            u1.phone = ph;
            u1.name = name;
            u1.password = pw;
            u1.lastname = lastname;
            u1.interests = topics;
            u1.role = rl;
            u1.email = em;
            u1.dateOfBirth = bd;

            try
            {
                
                // Check if the deserialization returned a valid object
                if (u1 == null)
                {
                    return BadRequest("user object reation failed");
                }

                // If deserialization is successful, return a success response (e.g., 200 OK)
                UserSignUp service = new UserSignUp(this.connectionString);
                bool flag =await  service.user(u1);
                if (flag)
                {
                    return Ok();
                }
                else
                {
                    return BadRequest();
                }
                
            }
            catch (JsonException ex) // Catch deserialization exceptions
            {
                // Return a bad request response with the exception message
                return BadRequest($"Deserialization error: {ex.Message}");
            }



        }


    }


}
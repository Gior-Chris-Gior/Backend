using Backend.Modules;
using Backend.Methods;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
namespace Backend.Controllers
{
    [ApiController]
    [Route("/UserLogin")]
    public class UserLoginController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> UserLogin(string connectionString, int userId)
        {
            var UserLogin = new UserLogin(connectionString);
            bool userExists = await UserLogin.getUser(userId);

            if (userExists != null)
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

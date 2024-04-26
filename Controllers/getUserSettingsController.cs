using Backend.Modules;
using Backend.Methods;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
namespace Backend.Controllers
{
    [ApiController]
    [Route("/getUserSettings")]
    public class getUserSettingsController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> getUserSettings(string connectionString, int userId)
        {
            user userToReturn = new user();
            getUserSettings request = new getUserSettings(connectionString);
            userToReturn = await request.getUser(userId);
            if(userToReturn != null)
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

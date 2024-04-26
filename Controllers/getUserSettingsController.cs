using DatabaseRead.Modules;
using DatabaseRead.Methods;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
namespace DatabaseRead.Controllers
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

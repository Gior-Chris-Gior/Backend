using Backend.Modules;
using Backend.Methods;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
namespace Backend.Controllers
{
    [ApiController]
    [Route("/getUserProfile")]
    public class getUserProfileController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetUserProfile(string connectionString, int userId)
        {
            UserProfile profileToReturn = new UserProfile();
            getUserProfile request = new getUserProfile(connectionString);
            profileToReturn = await request.getProfile(userId);
            if(profileToReturn != null)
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

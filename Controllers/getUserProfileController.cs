using DatabaseRead.Modules;
using DatabaseRead.Methods;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
namespace DatabaseRead.Controllers
{
    [ApiController]
    [Route("/getUserProfile")]
    public class getUserProfileController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetUserProfile(string connectionString, int userId)
        {
            userProfile profileToReturn = new userProfile();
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

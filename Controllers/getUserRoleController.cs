using Backend.Modules;
using Backend.Methods;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
namespace Backend.Controllers
{
    [ApiController]
    [Route("/getUserRole")]
    public class getUserRoleController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetUserRole(string connectionString, int userId)
        {
            UserRole userRoleToReturn = new UserRole();
            getUserRole request = new getUserRole(connectionString);
            userRoleToReturn = await request.getRole(userId);
            if (userRoleToReturn != null)
            {
                return Ok(JsonConvert.SerializeObject(userRoleToReturn));
            }
            else
            {
                return BadRequest(null);
            }
        }
    }
}
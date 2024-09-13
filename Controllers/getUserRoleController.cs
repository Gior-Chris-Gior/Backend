using Backend.Interfaces;
using Backend.Modules;
using Backend.Methods;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;



namespace Backend.Controllers
{
    [ApiController]
    [Route("/GetUserRole")]
    public class GetUserRoleController : ControllerBase
    {

        private readonly IApplicationConfiguration appConfig;
        private readonly string connectionString;

        public GetUserRoleController(IApplicationConfiguration appConfig)
        {
            this.appConfig = appConfig;
            this.connectionString = this.appConfig.ConnectionString;
        }

        [HttpGet]
        public async Task<IActionResult> GetUserRole(int userId)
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
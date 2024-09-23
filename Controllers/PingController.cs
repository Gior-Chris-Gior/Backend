using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/ping")]
    public class PingController : ControllerBase
    {

        [HttpGet]
        public IActionResult Ping()
        {
            return Ok(new { message = "Service is running.", timestamp = DateTime.UtcNow });
        }


        [HttpHead("admin")]
        public IActionResult HeadPingAdmin()
        {

            return Ok("Pong"+DateTime.UtcNow);
        }
    }
}

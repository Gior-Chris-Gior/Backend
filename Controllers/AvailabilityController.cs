using Backend.Interfaces;
using Backend.Methods.Users;
using Backend.Modules;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text.Json.Nodes;
using System.Threading.RateLimiting;
namespace Backend.Controllers
{
    [ApiController]
    [Route("/api/availability")]
    public class AvailabilityController : ControllerBase
    {
        private IApplicationConfiguration appConfig;
        private string connectionString;
        private readonly Availability _service;


        public AvailabilityController(IApplicationConfiguration appConfig)
        {
            this.appConfig = appConfig;

            this.connectionString = this.appConfig.connectionString;
            this._service = new Availability(this.connectionString);
        }

        [HttpGet("check/email/{email}")]
        public async Task<IActionResult> CheckEmailAvailability(string email)
        {
            if (email == null)
            {
                return BadRequest(new { error = "Empty Parameter" });
            }
            bool response = await _service.Email(email);
            return Ok(response);
        }

        [HttpPost("feedback/upload")]
        public async Task<IActionResult> CreateFeedback(int issuer_id, string feedback)
        {
            if (feedback == null)
            {
                return BadRequest(new { error = "Empty Parameter" }); 
            }

            bool response = await _service.Feedback(issuer_id, feedback);
            return Ok(response);
        }

    }
        
}

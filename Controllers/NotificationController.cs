using Backend.Interfaces;
using Backend.Methods;
using Backend.Modules;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text.Json.Nodes;
namespace Backend.Controllers
{
    [ApiController]
    [Route("/api/notifications")]
    public class NotificationController : ControllerBase
    {
        private string connectionString;
        private string encoderSecret;

        public NotificationController(IApplicationConfiguration appConfig)
        {
            connectionString = appConfig.connectionString;
        }
        [HttpGet("fetch/all/{id}/{offset}")]
        public async Task<IActionResult> FetchNotifications(int id, int offset)
        {
            int userId = (int)HttpContext.Items["id"];
            var request = new FetchNotifications(this.connectionString);
            List<Notification> notificationList = new List<Notification>();
            notificationList = await request.Fetch(id, offset);

            return Ok(notificationList);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateNotification([FromBody] Notification notification)
        {
            if (notification == null)
                return BadRequest("Empty Body");
            var request = new CreateNotification(this.connectionString);
            bool result = await request.ExecuteAsync(notification);

            if (result)
                return Ok("Notification Sent");
            return BadRequest("Unknown error");
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteNotification(int id)
        {
            var request = new DeleteNotification(this.connectionString);
            bool result = await request.ExecuteAsync(id);
            return Ok(result);
        }
    }
}

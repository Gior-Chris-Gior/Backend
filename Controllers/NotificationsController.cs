using Backend.Interfaces;
using Backend.Methods.Notifications;
using Backend.Modules;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text.Json.Nodes;
namespace Backend.Controllers
{
    [ApiController]
    [Route("/api/notifications")]
    public class NotificationsController : ControllerBase
    {
        private string connectionString;
        private string encoderSecret;
        private readonly FetchNotifications _fetchService;
        private readonly CreateNotification _createService;
        private readonly DeleteNotification _deleteService;

        public NotificationsController(IApplicationConfiguration appConfig)
        {
            connectionString = appConfig.connectionString;
            _fetchService = new FetchNotifications(this.connectionString);
            _createService = new CreateNotification(this.connectionString); 
            _deleteService = new DeleteNotification(this.connectionString);
        }
        [HttpGet("fetch/all/{id}/{pageNumber}")]
        public async Task<IActionResult> FetchNotifications(int id, int pageNumber)
        {
            //int userId = (int)HttpContext.Items["id"];

            List<Notification> notificationList = new List<Notification>();
            notificationList = await _fetchService.Fetch(id, pageNumber);

            return Ok(notificationList);
        }

        [HttpGet("fetch/{id}")]
        public async Task<IActionResult> FetchNot(int id)
        {
            var response = await _fetchService.FetchOne(id);
            if(response is null)
            {
                return NotFound($"No notification matches id:{id}");
            }
            return Ok(response);
        }


        [HttpPost("create")]
        public async Task<IActionResult> CreateNotification([FromBody] Notification notification)
        {
            if (notification == null)
                return BadRequest("Empty Body");
            
            bool result = await _createService.ExecuteAsync(notification);

            if (result)
                return Ok("Notification Sent");
            return BadRequest("Unknown error");
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteNotification(int id)
        {
            
            bool result = await _deleteService.ExecuteAsync(id);
            if (result)
            {
                return Ok("Deleted successfully!");
            }
            return BadRequest($"Deletion Failed: Id:{id} not existent or INTERNAL ERROR");
        }
    }
}

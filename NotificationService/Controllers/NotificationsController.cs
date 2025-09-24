using Microsoft.AspNetCore.Mvc;
using NotificationService.Models;

namespace NotificationService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        [HttpPost]
        public IActionResult Notify([FromBody] NotificationMessage message)
        {
            // Simulate notification (e.g., log, print, etc.)
            Console.WriteLine($"Notification for Customer {message.CustomerId}: {message.Message}");
            return Ok();
        }
    }
}

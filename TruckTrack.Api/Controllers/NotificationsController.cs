
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Service;

namespace TruckTrack.Api.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    [Authorize]
    public class NotificationsController(
        INotificationService notificationService
    ) : ControllerBase
    {
        // Get current user's notifications
        [HttpGet]
        public async Task<ActionResult<List<NotificationDto>>> GetMyNotifications()
        {
            var idClaim = User.FindFirstValue("sub");

            if (!int.TryParse(idClaim, out var userId))
                return Unauthorized();

            var notifications =
                await notificationService.GetMyNotificationsAsync(userId);

            var result = notifications.Select(n => new NotificationDto
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Message,
                Link = n.Link,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            }).ToList();

            return Ok(result);
        }

        // Get unread notifications count
        [HttpGet("unread-count")]
        public async Task<ActionResult<int>> GetUnreadCount()
        {
            var idClaim = User.FindFirstValue("sub");

            if (!int.TryParse(idClaim, out var userId))
                return Unauthorized();

            var count =
                await notificationService.GetUnreadCountAsync(userId);

            return Ok(new { unreadCount = count });
        }

        // Mark notification as read
        [HttpPatch("{id:int}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var idClaim = User.FindFirstValue("sub");

            if (!int.TryParse(idClaim, out var userId))
                return Unauthorized();

            await notificationService.MarkAsReadAsync(id, userId);

            return Ok(new
            {
                message = "Notification marked as read."
            });
        }
    }
}

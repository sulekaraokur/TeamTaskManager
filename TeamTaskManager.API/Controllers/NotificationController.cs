using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TeamTaskManager.API.Interfaces;

namespace TeamTaskManager.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class NotificationController(INotificationService service) : ControllerBase
{
    private int GetCurrentUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
        return claim != null ? int.Parse(claim.Value) : 0;
    }

    [HttpGet]
    public async Task<IActionResult> GetNotifications()
    {
        var userId = GetCurrentUserId();
        if (userId == 0) return Unauthorized();
        
        var notifications = await service.GetUserNotificationsAsync(userId);
        return Ok(notifications);
    }

    [HttpPut("{id}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var userId = GetCurrentUserId();
        if (userId == 0) return Unauthorized();

        var success = await service.MarkAsReadAsync(userId, id);
        if (!success) return NotFound();

        return Ok(new { success = true });
    }

    [HttpDelete("clear")]
    public async Task<IActionResult> ClearAll()
    {
        var userId = GetCurrentUserId();
        if (userId == 0) return Unauthorized();

        await service.ClearAllAsync(userId);
        return Ok(new { success = true });
    }
}

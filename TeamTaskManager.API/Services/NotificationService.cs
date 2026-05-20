using Microsoft.AspNetCore.SignalR;
using TeamTaskManager.API.Hubs;
using TeamTaskManager.API.Entities;
using TeamTaskManager.API.Interfaces;

namespace TeamTaskManager.API.Services;

public class NotificationService(INotificationRepository repository, IHubContext<NotificationHub> hubContext) : INotificationService
{
    public async Task<IEnumerable<Notification>> GetUserNotificationsAsync(int userId)
    {
        return await repository.GetUserNotificationsAsync(userId);
    }

    public async Task<bool> MarkAsReadAsync(int userId, int notificationId)
    {
        var notif = await repository.GetByIdAsync(notificationId);
        if (notif == null) return false;
        if (notif.UserId != userId) return false;
        
        notif.IsRead = true;
        await repository.UpdateAsync(notif);
        return await repository.SaveChangesAsync();
    }

    public async Task<bool> ClearAllAsync(int userId)
    {
        await repository.DeleteUserNotificationsAsync(userId);
        return await repository.SaveChangesAsync();
    }

    public async Task CreateNotificationAsync(int userId, string title, string message, string type = "info")
    {
        var notif = new Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            Type = type,
            CreatedAt = TeamTaskManager.API.Helpers.DateTimeHelper.GetTurkeyTime(),
            IsRead = false
        };
        await repository.AddAsync(notif);
        await repository.SaveChangesAsync();

        // Push real-time notification
        await hubContext.Clients.User(userId.ToString()).SendAsync("ReceiveNotification", new {
            id = notif.Id,
            title = notif.Title,
            message = notif.Message,
            type = notif.Type,
            createdAt = notif.CreatedAt
        });
    }
}


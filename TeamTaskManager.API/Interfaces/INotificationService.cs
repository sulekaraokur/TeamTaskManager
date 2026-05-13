using TeamTaskManager.API.Entities;

namespace TeamTaskManager.API.Interfaces;

public interface INotificationService
{
    Task<IEnumerable<Notification>> GetUserNotificationsAsync(int userId);
    Task<bool> MarkAsReadAsync(int userId, int notificationId);
    Task<bool> ClearAllAsync(int userId);
    Task CreateNotificationAsync(int userId, string title, string message, string type = "info");
}

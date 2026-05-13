using TeamTaskManager.API.Entities;

namespace TeamTaskManager.API.Interfaces;

public interface INotificationRepository
{
    Task<IEnumerable<Notification>> GetUserNotificationsAsync(int userId);
    Task<Notification?> GetByIdAsync(int id);
    Task AddAsync(Notification notification);
    Task UpdateAsync(Notification notification);
    Task DeleteUserNotificationsAsync(int userId);
    Task<bool> SaveChangesAsync();
}

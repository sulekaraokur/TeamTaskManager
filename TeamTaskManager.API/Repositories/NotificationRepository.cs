using Microsoft.EntityFrameworkCore;
using TeamTaskManager.API.Data;
using TeamTaskManager.API.Entities;
using TeamTaskManager.API.Interfaces;

namespace TeamTaskManager.API.Repositories;

public class NotificationRepository(AppDbContext context) : INotificationRepository
{
    public async Task<IEnumerable<Notification>> GetUserNotificationsAsync(int userId)
    {
        return await context.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task<Notification?> GetByIdAsync(int id)
    {
        return await context.Notifications.FindAsync(id);
    }

    public async Task AddAsync(Notification notification)
    {
        await context.Notifications.AddAsync(notification);
    }

    public async Task UpdateAsync(Notification notification)
    {
        context.Notifications.Update(notification);
    }

    public async Task DeleteUserNotificationsAsync(int userId)
    {
        var notifications = await context.Notifications.Where(n => n.UserId == userId).ToListAsync();
        context.Notifications.RemoveRange(notifications);
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await context.SaveChangesAsync() > 0;
    }
}

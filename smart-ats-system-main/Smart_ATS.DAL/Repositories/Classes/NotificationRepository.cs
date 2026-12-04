using Microsoft.EntityFrameworkCore;
using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Repositories.Interfaces;


namespace Smart_ATS.DAL.Repositories.Classes
{
    public class NotificationRepository : GenericRepository<Notification>, INotificationRepository
    {
        public NotificationRepository(AppDBContext context) : base(context) { }

        public async Task<IEnumerable<Notification>> GetForUserAsync(string userId, bool unreadOnly = false)
        {
            var query = context.Notifications.Where(n => n.UserId == userId);
            if (unreadOnly) query = query.Where(n => !n.IsRead);
            return await query.OrderByDescending(n => n.CreatedAt).ToListAsync();
        }

        public async Task MarkAsReadAsync(int notificationId)
        {
            var notification = await context.Notifications.FindAsync(notificationId);
            if (notification is not null)
            {
                notification.IsRead = true;
                await context.SaveChangesAsync();
            }
        }
    }
}

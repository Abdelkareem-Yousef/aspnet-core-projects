using Smart_ATS.DAL.Entities;

namespace Smart_ATS.DAL.Repositories.Interfaces
{
    public interface INotificationRepository : IGenericRepository<Notification>
    {
        Task<IEnumerable<Notification>> GetForUserAsync(string userId, bool unreadOnly = false);
        Task MarkAsReadAsync(int notificationId);
    }
}

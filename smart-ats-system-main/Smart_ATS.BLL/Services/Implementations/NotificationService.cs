using Smart_ATS.BLL.Common;
using Smart_ATS.BLL.DTOs;
using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.BLL.Services.Implementations
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepo;

        public NotificationService(INotificationRepository notificationRepo) => _notificationRepo = notificationRepo;

        public async Task NotifyAsync(string userId, string message, string? linkUrl = null)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(message)) return;

            await _notificationRepo.Addasync(new Notification
            {
                UserId = userId,
                Message = message,
                LinkUrl = linkUrl,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });
        }

        public async Task<IReadOnlyList<NotificationDto>> GetForUserAsync(string userId, bool unreadOnly = false)
        {
            var items = await _notificationRepo.GetForUserAsync(userId, unreadOnly);
            return items.Select(n => new NotificationDto
            {
                Id = n.Id,
                Message = n.Message,
                LinkUrl = n.LinkUrl,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            }).ToList();
        }

        public async Task<int> GetUnreadCountAsync(string userId) =>
            (await _notificationRepo.GetForUserAsync(userId, unreadOnly: true)).Count();

        public async Task<ServiceResult> MarkAsReadAsync(int notificationId, string userId)
        {
            var notification = await _notificationRepo.GetByIdAsync(notificationId);
            if (notification is null || notification.UserId != userId)
                return ServiceResult.Failure("Notification not found.");

            await _notificationRepo.MarkAsReadAsync(notificationId);
            return ServiceResult.Success();
        }

        public async Task MarkAllAsReadAsync(string userId)
        {
            var unread = await _notificationRepo.GetForUserAsync(userId, unreadOnly: true);
            foreach (var n in unread)
                await _notificationRepo.MarkAsReadAsync(n.Id);
        }
    }
}

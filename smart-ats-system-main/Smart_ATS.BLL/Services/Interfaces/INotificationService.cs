using Smart_ATS.BLL.Common;
using Smart_ATS.BLL.DTOs;

namespace Smart_ATS.BLL.Services.Interfaces
{
    public interface INotificationService
    {
        Task NotifyAsync(string userId, string message, string? linkUrl = null);

        Task<IReadOnlyList<NotificationDto>> GetForUserAsync(string userId, bool unreadOnly = false);

        Task<int> GetUnreadCountAsync(string userId);

        /// <summary>Only the notification's owner can mark it read.</summary>
        Task<ServiceResult> MarkAsReadAsync(int notificationId, string userId);

        Task MarkAllAsReadAsync(string userId);
    }
}

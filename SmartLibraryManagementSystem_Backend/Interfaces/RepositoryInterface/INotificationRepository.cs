using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface
{
    public interface INotificationRepository
    {
        Task<IEnumerable<NotificationDto>> GetUserNotificationsAsync(Guid userId, string tenantId);
        Task<Notification> CreateNotificationAsync(CreateNotificationDto dto, string tenantId);
        Task<bool> MarkAsSentAsync(Guid id, string tenantId);
        Task<int> CreateOverdueRemindersAsync(string tenantId);
        Task<bool> CreateReservationReadyNotificationAsync(Guid reservationId, string tenantId);
    }
}
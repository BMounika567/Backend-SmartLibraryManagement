using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly ContextClass _context;
        public NotificationRepository(ContextClass context)
        {
            _context = context;
        }
        public async Task<IEnumerable<NotificationDto>> GetUserNotificationsAsync(Guid userId, string tenantId)
        {
            var tenantGuid = Guid.Parse(tenantId);
            return await _context.Notifications
                .Where(n => n.UserId == userId && n.TenantId == tenantGuid)
                .Include(n => n.User)
                .OrderByDescending(n => n.CreatedDate)
                .Select(n => new NotificationDto
                {
                    Id = n.Id,
                    UserId = n.UserId,
                    Message = n.Message,
                    IsEmailSent = n.IsEmailSent,
                    SentDate = n.SentDate,
                    CreatedDate = n.CreatedDate,
                    UserName = n.User.Name
                })
                .ToListAsync();
        }
        public async Task<Notification> CreateNotificationAsync(CreateNotificationDto dto, string tenantId)
        {
            var notification = new Notification
            {
                Id = Guid.NewGuid(),
                TenantId = Guid.Parse(tenantId),
                UserId = dto.UserId,
                Message = dto.Message,
                IsEmailSent = false
            };
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return notification;
        }
        public async Task<bool> MarkAsSentAsync(Guid id, string tenantId)
        {
            var tenantGuid = Guid.Parse(tenantId);
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == id && n.TenantId == tenantGuid);
            if (notification == null) return false;
            notification.IsEmailSent = true;
            notification.SentDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<int> CreateOverdueRemindersAsync(string tenantId)
        {
            var tenantGuid = Guid.Parse(tenantId);
            var overdueIssues = await _context.BookIssues
                .Where(bi => bi.TenantId == tenantGuid && 
                           !bi.IsReturned && 
                           bi.DueDate < DateTime.UtcNow)
                .Include(bi => bi.User)
                .Include(bi => bi.BookCopy)
                .ThenInclude(bc => bc.Book)
                .ToListAsync();
            var notifications = new List<Notification>();
            foreach (var issue in overdueIssues)
            {
                var daysPastDue = (DateTime.UtcNow - issue.DueDate).Days;
                var message = $"Book '{issue.BookCopy.Book.Title}' is {daysPastDue} days overdue. Please return it to avoid additional fines.";
                notifications.Add(new Notification
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenantGuid,
                    UserId = issue.UserId,
                    Message = message,
                    IsEmailSent = false
                });
            }
            if (notifications.Any())
            {
                _context.Notifications.AddRange(notifications);
                await _context.SaveChangesAsync();
            }
            return notifications.Count;
        }
        public async Task<bool> CreateReservationReadyNotificationAsync(Guid reservationId, string tenantId)
        {
            var tenantGuid = Guid.Parse(tenantId);
            var reservation = await _context.BookReservations
                .Where(br => br.Id == reservationId && br.TenantId == tenantGuid)
                .Include(br => br.Book)
                .FirstOrDefaultAsync();
            if (reservation == null) return false;
            var message = $"Your reserved book '{reservation.Book.Title}' is now available for pickup.";
            var notification = new Notification
            {
                Id = Guid.NewGuid(),
                TenantId = tenantGuid,
                UserId = reservation.UserId,
                Message = message,
                IsEmailSent = false
            };
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
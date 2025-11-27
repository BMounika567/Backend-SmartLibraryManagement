using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public interface IAuditService
    {
        Task LogAsync(string action, string entityType, Guid? entityId, Guid? userId, string tenantId, object? oldValues = null, object? newValues = null);
        Task<IEnumerable<AuditLogDto>> GetAuditLogsAsync(Guid tenantId, int page, int pageSize, string? action = null, string? entityType = null);
        Task<int> GetTotalCountAsync(Guid tenantId, string? action = null, string? entityType = null);
        Task<IEnumerable<AuditLogDto>> GetUserActivityAsync(Guid userId, Guid tenantId, int days);
        Task<IEnumerable<object>> GetSystemActivityAsync(Guid tenantId, int hours);
    }
    public class AuditService : IAuditService
    {
        private readonly IAuditRepository _auditRepository;
        public AuditService(IAuditRepository auditRepository)
        {
            _auditRepository = auditRepository;
        }
        public async Task LogAsync(string action, string entityType, Guid? entityId, Guid? userId, string tenantId, object? oldValues = null, object? newValues = null)
        {
            var auditLog = new AuditLog
            {
                TenantId = Guid.Parse(tenantId),
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                PerformedBy = userId,
                Timestamp = DateTime.UtcNow,
                OldValues = oldValues != null ? System.Text.Json.JsonSerializer.Serialize(oldValues) : null,
                NewValues = newValues != null ? System.Text.Json.JsonSerializer.Serialize(newValues) : null,
                CreatedDate = DateTime.UtcNow
            };
            await _auditRepository.CreateAsync(auditLog);
        }
        public async Task<IEnumerable<AuditLogDto>> GetAuditLogsAsync(Guid tenantId, int page, int pageSize, string? action = null, string? entityType = null)
        {
            return await _auditRepository.GetAuditLogsAsync(tenantId, page, pageSize, action, entityType);
        }
        public async Task<int> GetTotalCountAsync(Guid tenantId, string? action = null, string? entityType = null)
        {
            return await _auditRepository.GetTotalCountAsync(tenantId, action, entityType);
        }
        public async Task<IEnumerable<AuditLogDto>> GetUserActivityAsync(Guid userId, Guid tenantId, int days)
        {
            return await _auditRepository.GetUserActivityAsync(userId, tenantId, days);
        }
        public async Task<IEnumerable<object>> GetSystemActivityAsync(Guid tenantId, int hours)
        {
            return await _auditRepository.GetSystemActivityAsync(tenantId, hours);
        }
    }
}
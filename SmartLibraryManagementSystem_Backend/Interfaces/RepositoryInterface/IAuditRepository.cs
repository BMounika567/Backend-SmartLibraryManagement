using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface
{
    public interface IAuditRepository
    {
        Task<AuditLog> CreateAsync(AuditLog auditLog);
        Task<IEnumerable<AuditLogDto>> GetAuditLogsAsync(Guid tenantId, int page, int pageSize, string? action = null, string? entityType = null);
        Task<int> GetTotalCountAsync(Guid tenantId, string? action = null, string? entityType = null);
        Task<IEnumerable<AuditLogDto>> GetUserActivityAsync(Guid userId, Guid tenantId, int days);
        Task<IEnumerable<object>> GetSystemActivityAsync(Guid tenantId, int hours);
    }
}
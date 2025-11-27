using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class AuditRepository : IAuditRepository
    {
        private readonly ContextClass _context;
        public AuditRepository(ContextClass context)
        {
            _context = context;
        }
        public async Task<AuditLog> CreateAsync(AuditLog auditLog)
        {
            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();
            return auditLog;
        }
        public async Task<IEnumerable<AuditLogDto>> GetAuditLogsAsync(Guid tenantId, int page, int pageSize, string? action = null, string? entityType = null)
        {
            var query = _context.AuditLogs.Where(a => a.TenantId == tenantId);
            if (!string.IsNullOrEmpty(action))
                query = query.Where(a => a.Action.Contains(action));
            if (!string.IsNullOrEmpty(entityType))
                query = query.Where(a => a.EntityType == entityType);
            return await query
                .Include(a => a.User)
                .OrderByDescending(a => a.Timestamp)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new AuditLogDto
                {
                    Id = a.Id,
                    Action = a.Action,
                    EntityType = a.EntityType,
                    EntityId = a.EntityId,
                    UserName = a.User != null ? a.User.Name : "System",
                    Timestamp = a.Timestamp,
                    OldValues = a.OldValues,
                    NewValues = a.NewValues
                })
                .ToListAsync();
        }
        public async Task<int> GetTotalCountAsync(Guid tenantId, string? action = null, string? entityType = null)
        {
            var query = _context.AuditLogs.Where(a => a.TenantId == tenantId);
            if (!string.IsNullOrEmpty(action))
                query = query.Where(a => a.Action.Contains(action));
            if (!string.IsNullOrEmpty(entityType))
                query = query.Where(a => a.EntityType == entityType);
            return await query.CountAsync();
        }
        public async Task<IEnumerable<AuditLogDto>> GetUserActivityAsync(Guid userId, Guid tenantId, int days)
        {
            var fromDate = DateTime.UtcNow.AddDays(-days);
            return await _context.AuditLogs
                .Where(a => a.TenantId == tenantId && a.PerformedBy == userId && a.Timestamp >= fromDate)
                .OrderByDescending(a => a.Timestamp)
                .Select(a => new AuditLogDto
                {
                    Id = a.Id,
                    Action = a.Action,
                    EntityType = a.EntityType,
                    EntityId = a.EntityId,
                    Timestamp = a.Timestamp,
                    OldValues = a.OldValues,
                    NewValues = a.NewValues
                })
                .ToListAsync();
        }
        public async Task<IEnumerable<object>> GetSystemActivityAsync(Guid tenantId, int hours)
        {
            var fromTime = DateTime.UtcNow.AddHours(-hours);
            return await _context.AuditLogs
                .Where(a => a.TenantId == tenantId && a.Timestamp >= fromTime)
                .GroupBy(a => new { a.Action, Hour = a.Timestamp.Hour })
                .Select(g => new
                {
                    Action = g.Key.Action,
                    Hour = g.Key.Hour,
                    Count = g.Count()
                })
                .OrderBy(x => x.Hour)
                .ToListAsync();
        }
    }
}
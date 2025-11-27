using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.Services;
using Microsoft.AspNetCore.Authorization;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AuditController : BaseController
    {
        private readonly IAuditService _auditService;
        public AuditController(IAuditService auditService)
        {
            _auditService = auditService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAuditLogs([FromQuery] int page = 1, [FromQuery] int pageSize = 50, [FromQuery] string? action = null, [FromQuery] string? entityType = null)
        {
            try
            {
                var tenantId = GetTenantId();
                var logs = await _auditService.GetAuditLogsAsync(tenantId, page, pageSize, action, entityType);
                var totalCount = await _auditService.GetTotalCountAsync(tenantId, action, entityType);
                return Ok(new { success = true, data = logs, totalCount, page, pageSize });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserActivity(Guid userId, [FromQuery] int days = 30)
        {
            try
            {
                var tenantId = GetTenantId();
                var activities = await _auditService.GetUserActivityAsync(userId, tenantId, days);
                return Ok(new { success = true, data = activities });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("system")]
        public async Task<IActionResult> GetSystemActivity([FromQuery] int hours = 24)
        {
            try
            {
                var tenantId = GetTenantId();
                var activities = await _auditService.GetSystemActivityAsync(tenantId, hours);
                return Ok(new { success = true, data = activities });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}
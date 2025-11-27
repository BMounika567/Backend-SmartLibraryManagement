using Microsoft.AspNetCore.Mvc.Filters;
using SmartLibraryManagementSystem_Backend.Services;
using System.Security.Claims;
namespace SmartLibraryManagementSystem_Backend.Attributes
{
    public class AuditAttribute : ActionFilterAttribute
    {
        private readonly string _action;
        private readonly string _entityType;
        public AuditAttribute(string action, string entityType)
        {
            _action = action;
            _entityType = entityType;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            await next();
            var auditService = context.HttpContext.RequestServices.GetService<IAuditService>();
            if (auditService != null)
            {
                var userId = GetUserId(context);
                var tenantId = GetTenantId(context);
                if (userId.HasValue && !string.IsNullOrEmpty(tenantId))
                {
                    await auditService.LogAsync(_action, _entityType, null, userId, tenantId);
                }
            }
        }
        private Guid? GetUserId(ActionExecutingContext context)
        {
            var userIdClaim = context.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
        }
        private string? GetTenantId(ActionExecutingContext context)
        {
            return context.HttpContext.User.FindFirst("TenantId")?.Value;
        }
    }
}
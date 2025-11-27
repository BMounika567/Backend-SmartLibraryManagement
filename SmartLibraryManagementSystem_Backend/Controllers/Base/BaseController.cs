using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using System.Security.Claims;
namespace SmartLibraryManagementSystem_Backend.Controllers.Base
{
    public class BaseController : ControllerBase
    {
        protected Guid GetTenantId()
        {
            var tenantIdClaim = User.FindFirst("TenantId")?.Value;
            if (string.IsNullOrEmpty(tenantIdClaim) || !Guid.TryParse(tenantIdClaim, out var tenantId))
            {
                throw new UnauthorizedAccessException("Invalid or missing tenant information");
            }
            return tenantId;
        }
        protected async Task<Guid> GetTenantIdAsync([FromServices] ContextClass context)
        {
            var tenantIdClaim = User.FindFirst("TenantId")?.Value;
            if (!string.IsNullOrEmpty(tenantIdClaim) && Guid.TryParse(tenantIdClaim, out var tenantId))
            {
                return tenantId;
            }
            var userId = GetUserId();
            var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user != null && user.TenantId != Guid.Empty)
            {
                return user.TenantId;
            }
            throw new UnauthorizedAccessException("Invalid or missing tenant information");
        }
        protected Guid GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? 
                             User.FindFirst("http:
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                throw new UnauthorizedAccessException("Invalid or missing user information");
            }
            return userId;
        }
        protected string GetUserRole()
        {
            return User.FindFirst("Role")?.Value ?? throw new UnauthorizedAccessException("Invalid or missing role information");
        }
    }
}
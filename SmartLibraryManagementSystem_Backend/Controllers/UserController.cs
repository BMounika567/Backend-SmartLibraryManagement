using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : BaseController
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpGet]
        public async Task<IActionResult> GetUsers([FromQuery] string? role = null)
        {
            try
            {
                var tenantId = GetTenantId();
                var users = await _userService.GetUsersByLibraryAsync(tenantId);
                if (!string.IsNullOrEmpty(role))
                {
                    users = users.Where(u => u.Role.Equals(role, StringComparison.OrdinalIgnoreCase));
                }
                return Ok(new { success = true, data = users });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            try
            {
                var user = await _userService.GetByIdAsync(id);
                if (user == null) return NotFound(new { success = false, message = "User not found" });
                return Ok(new { success = true, data = user });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("update-profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] DTOs.Profile.UpdateProfileDto dto)
        {
            try
            {
                var userId = GetUserId();
                var tenantId = GetTenantId();
                var updatedUser = await _userService.UpdateUserAsync(userId, new DTOs.UpdateUserDto 
                { 
                    Name = dto.Name, 
                    PhoneNumber = dto.PhoneNumber 
                }, tenantId);
                return Ok(new { success = true, message = "Profile updated successfully", data = updatedUser });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}
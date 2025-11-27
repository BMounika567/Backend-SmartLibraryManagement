using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserManagementController : BaseController
    {
        private readonly IUserService _userService;
        public UserManagementController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllUsersGet()
        {
            try
            {
                var tenantId = GetTenantId();
                var users = await _userService.GetUsersByLibraryAsync(tenantId);
                return Ok(new { success = true, data = users });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserByIdGet(Guid userId)
        {
            try
            {
                var user = await _userService.GetByIdAsync(userId);
                if (user == null) return NotFound(new { success = false, message = "User not found" });
                return Ok(new { success = true, data = user });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-all")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var tenantId = GetTenantId();
                var users = await _userService.GetUsersByLibraryAsync(tenantId);
                return Ok(new { success = true, data = users });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingApprovalsGet()
        {
            try
            {
                var tenantId = GetTenantId();
                var users = await _userService.GetPendingApprovalUsersAsync(tenantId);
                return Ok(new { success = true, data = users });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("pending")]
        public async Task<IActionResult> GetPendingApprovals()
        {
            try
            {
                var tenantId = GetTenantId();
                var users = await _userService.GetPendingApprovalUsersAsync(tenantId);
                return Ok(new { success = true, data = users });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get")]
        public async Task<IActionResult> GetUserById([FromBody] GetUserDto dto)
        {
            try
            {
                var user = await _userService.GetByIdAsync(dto.UserId);
                if (user == null) return NotFound(new { success = false, message = "User not found" });
                return Ok(new { success = true, data = user });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("update")]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserWithIdDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                var tenantId = GetTenantId();
                var user = await _userService.UpdateUserAsync(dto.UserId, dto, tenantId);
                return Ok(new { success = true, data = user, message = "User updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("approve")]
        public async Task<IActionResult> ApproveUser([FromBody] ApproveUserDto dto)
        {
            try
            {
                var approvedBy = GetUserId();
                var user = await _userService.ApproveUserAsync(dto.UserId, approvedBy);
                return Ok(new { success = true, data = user, message = "User approved successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("reject")]
        public async Task<IActionResult> RejectUser([FromBody] RejectUserDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                var rejectedBy = GetUserId();
                var user = await _userService.RejectUserAsync(dto.UserId, dto.Reason ?? "No reason provided", rejectedBy);
                return Ok(new { success = true, data = user, message = "User rejected" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("delete")]
        public async Task<IActionResult> DeleteUser([FromBody] DeleteUserDto dto)
        {
            try
            {
                var deletedBy = GetUserId();
                var tenantId = GetTenantId();
                await _userService.DeleteUserAsync(dto.UserId, deletedBy, tenantId);
                return Ok(new { success = true, message = "User deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
    public class GetUserDto
    {
        public Guid UserId { get; set; }
    }
    public class UpdateUserWithIdDto : UpdateUserDto
    {
        public Guid UserId { get; set; }
    }
    public class ApproveUserDto
    {
        public Guid UserId { get; set; }
    }
    public class RejectUserDto : ApproveRejectDto
    {
        public Guid UserId { get; set; }
    }
    public class DeleteUserDto
    {
        public Guid UserId { get; set; }
    }
}
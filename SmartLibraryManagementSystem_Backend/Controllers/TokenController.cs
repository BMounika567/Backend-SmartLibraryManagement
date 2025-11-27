using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.DTOs.Auth;
using SmartLibraryManagementSystem_Backend.Interfaces;
using System.Security.Claims;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TokenController : ControllerBase
    {
        private readonly IAuthService _authService;
        public TokenController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpGet("test-users")]
        public async Task<IActionResult> TestUsers([FromServices] SmartLibraryManagementSystem_Backend.Data.ContextClass context)
        {
            var users = await context.Users.Select(u => new { u.Email, u.Role, u.TenantId, u.IsApprovedByAdmin }).ToListAsync();
            var libraries = await context.Libraries.Select(l => new { l.Id, l.Code, l.Name }).ToListAsync();
            return Ok(new { users, libraries });
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                var result = await _authService.LoginAsync(dto);
                return Ok(new { success = true, data = result, message = "Login successful" });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { success = false, message = ex.Message });
            }
        }
    }
}
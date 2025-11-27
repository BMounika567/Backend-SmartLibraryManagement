using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.DTOs.Auth;
using SmartLibraryManagementSystem_Backend.DTOs.LibrarianInvitation;
using SmartLibraryManagementSystem_Backend.Interfaces;
using SmartLibraryManagementSystem_Backend.Models;
using SmartLibraryManagementSystem_Backend.Data;
using AutoMapper;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserRegistrationController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IMapper _mapper;
        public UserRegistrationController(IAuthService authService, IMapper mapper)
        {
            _authService = authService;
            _mapper = mapper;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                var result = await _authService.RegisterAsync(dto);
                return Ok(new { success = true, data = result, message = "Registration successful. Please wait for admin approval." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("register-library-member")]
        public async Task<IActionResult> RegisterLibraryMember([FromBody] LibraryMemberRegistrationDto dto, [FromServices] ContextClass context)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                var libraryExists = await context.Libraries.AnyAsync(l => l.Id == dto.TenantId);
                if (!libraryExists)
                    return BadRequest(new { success = false, message = "Library not found" });
                var existingUser = await context.Users.AnyAsync(u => u.Email == dto.Email);
                if (existingUser)
                    return BadRequest(new { success = false, message = "User already exists" });
                var user = _mapper.Map<User>(dto);
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
                user.Role = "Member";
                user.IsApprovedByAdmin = false;
                user.LibraryMembershipId = $"MEM-{new Random().Next(100000, 999999)}";
                user.CreatedDate = DateTime.UtcNow;
                context.Users.Add(user);
                await context.SaveChangesAsync();
                return Ok(new { success = true, message = "Registration successful. Please wait for admin approval." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("accept-invitation/{token}")]
        [AllowAnonymous]
        public async Task<IActionResult> AcceptInvitation(string token, [FromServices] ContextClass context)
        {
            try
            {
                var invitation = await context.LibrarianInvitations
                    .FirstOrDefaultAsync(i => i.InvitationCode == token && 
                                            !i.IsUsed && 
                                            i.ExpiresAt > DateTime.UtcNow);
                if (invitation == null)
                    return BadRequest(new { success = false, message = "Invalid or expired invitation" });
                var existingUser = await context.Users.FirstOrDefaultAsync(u => u.Email == invitation.Email);
                if (existingUser != null)
                {
                    var loginResult = await _authService.LoginAsync(new LoginDto 
                    { 
                        Email = existingUser.Email, 
                        Password = "LibraryPass123", 
                        LibraryCode = (await context.Libraries.FirstOrDefaultAsync(l => l.Id == existingUser.TenantId))?.Code ?? "" 
                    });
                    return Ok(new { success = true, data = loginResult, message = "Welcome back!" });
                }
                var librarian = new User
                {
                    Name = invitation.Name,
                    Email = invitation.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("LibraryPass123"),
                    TenantId = invitation.TenantId,
                    Role = "Librarian",
                    IsApprovedByAdmin = true,
                    LibraryMembershipId = $"LIB-{new Random().Next(100000, 999999)}",
                    CreatedDate = DateTime.UtcNow
                };
                context.Users.Add(librarian);
                invitation.IsUsed = true;
                invitation.UsedAt = DateTime.UtcNow;
                await context.SaveChangesAsync();
                var library = await context.Libraries.FirstOrDefaultAsync(l => l.Id == invitation.TenantId);
                var autoLoginResult = await _authService.LoginAsync(new LoginDto 
                { 
                    Email = librarian.Email, 
                    Password = "LibraryPass123", 
                    LibraryCode = library?.Code ?? "" 
                });
                return Ok(new { success = true, data = autoLoginResult, message = "Welcome! You've been registered and logged in successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("register-librarian")]
        public async Task<IActionResult> RegisterLibrarian([FromBody] LibrarianRegistrationDto dto, [FromServices] ContextClass context)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                var invitation = await context.LibrarianInvitations
                    .FirstOrDefaultAsync(i => i.InvitationCode == dto.InvitationCode && 
                                            i.Email == dto.Email && 
                                            !i.IsUsed && 
                                            i.ExpiresAt > DateTime.UtcNow);
                if (invitation == null)
                    return BadRequest(new { success = false, message = "Invalid or expired invitation code" });
                var existingUser = await context.Users.AnyAsync(u => u.Email == dto.Email);
                if (existingUser)
                    return BadRequest(new { success = false, message = "User already exists" });
                var librarian = _mapper.Map<User>(dto);
                librarian.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
                librarian.TenantId = invitation.TenantId;
                librarian.Role = "Librarian";
                librarian.IsApprovedByAdmin = true;
                librarian.LibraryMembershipId = $"LIB-{new Random().Next(100000, 999999)}";
                librarian.CreatedDate = DateTime.UtcNow;
                context.Users.Add(librarian);
                invitation.IsUsed = true;
                invitation.UsedAt = DateTime.UtcNow;
                await context.SaveChangesAsync();
                return Ok(new { success = true, message = "Librarian registered successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}
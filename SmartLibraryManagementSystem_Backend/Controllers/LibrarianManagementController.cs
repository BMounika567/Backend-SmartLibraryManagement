using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.DTOs.LibrarianInvitation;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Models;
using System.Security.Claims;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "LibraryAdmin")]
    public class LibrarianManagementController : ControllerBase
    {
        private readonly ContextClass _context;
        private readonly IEmailService _emailService;
        public LibrarianManagementController(ContextClass context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }
        [HttpPost("invite")]
        public async Task<IActionResult> InviteLibrarian([FromBody] CreateLibrarianInvitationDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                var tenantId = Guid.Parse(User.FindFirst("TenantId")?.Value!);
                var createdBy = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var existingUser = await _context.Users.AnyAsync(u => u.Email == dto.Email);
                if (existingUser)
                    return BadRequest(new { success = false, message = "User with this email already exists" });
                var invitationCode = GenerateInvitationCode();
                var invitation = new LibrarianInvitation
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    InvitationCode = invitationCode,
                    TenantId = tenantId,
                    CreatedBy = createdBy,
                    ExpiresAt = DateTime.UtcNow.AddDays(7),
                    CreatedDate = DateTime.UtcNow
                };
                _context.LibrarianInvitations.Add(invitation);
                await _context.SaveChangesAsync();
                var emailSubject = "Librarian Invitation - Smart Library Management System";
                var emailMessage = $@"
                    <h3>You've been invited to join as a Librarian!</h3>
                    <p>Hello {dto.Name},</p>
                    <p>You have been invited to join our library management system as a Librarian.</p>
                    <div style='background: #e8f5e8; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                        <h4 style='margin: 0; color: #2d5a2d;'>Your Invitation Code:</h4>
                        <h2 style='margin: 10px 0; color: #2d5a2d; font-family: monospace;'>{invitationCode}</h2>
                    </div>
                    <p><strong>Instructions:</strong></p>
                    <ol>
                        <li>Use the registration link provided by your admin</li>
                        <li>Enter your details and the invitation code above</li>
                        <li>Complete your registration</li>
                    </ol>
                    <p><strong>Important:</strong> This invitation expires on {invitation.ExpiresAt:MMM dd, yyyy} at {invitation.ExpiresAt:HH:mm} UTC.</p>
                    <p>If you have any questions, please contact your library administrator.</p>
                ";
                await _emailService.SendEmailAsync(dto.Email, emailSubject, emailMessage, dto.Name);
                return Ok(new 
                { 
                    success = true, 
                    data = new { invitationCode, email = dto.Email, expiresAt = invitation.ExpiresAt },
                    message = $"Librarian invitation sent to {dto.Email}. Invitation code: {invitationCode}" 
                });
            }
            catch (Exception ex)
            {
                var innerMessage = ex.InnerException?.Message ?? "No inner exception";
                return BadRequest(new { success = false, message = ex.Message, innerException = innerMessage });
            }
        }
        [HttpGet("invitations")]
        public async Task<IActionResult> GetInvitations()
        {
            try
            {
                var tenantId = Guid.Parse(User.FindFirst("TenantId")?.Value!);
                var invitations = await _context.LibrarianInvitations
                    .Where(i => i.TenantId == tenantId)
                    .OrderByDescending(i => i.CreatedDate)
                    .ToListAsync();
                return Ok(new { success = true, data = invitations });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        private string GenerateInvitationCode()
        {
            var random = new Random();
            return random.Next(100000, 999999).ToString();
        }
    }
}
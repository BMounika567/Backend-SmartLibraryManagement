using AutoMapper;
using SmartLibraryManagementSystem_Backend.DTOs.LibrarianInvitation;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class LibrarianInvitationService : ILibrarianInvitationService
    {
        private readonly ILibrarianInvitationRepository _repo;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;
        public LibrarianInvitationService(ILibrarianInvitationRepository repo, IMapper mapper, IEmailService emailService)
        {
            _repo = repo;
            _mapper = mapper;
            _emailService = emailService;
        }
        public async Task<IEnumerable<LibrarianInvitationDto>> GetAllAsync()
        {
            var invitations = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<LibrarianInvitationDto>>(invitations);
        }
        public async Task<IEnumerable<LibrarianInvitationDto>> GetAllAsync(Guid tenantId)
        {
            var invitations = await _repo.GetAllAsync(tenantId);
            return _mapper.Map<IEnumerable<LibrarianInvitationDto>>(invitations);
        }
        public async Task<LibrarianInvitationDto> GetByIdAsync(Guid id)
        {
            var invitation = await _repo.GetByIdAsync(id)
                ?? throw new Exception("Librarian invitation not found");
            return _mapper.Map<LibrarianInvitationDto>(invitation);
        }
        public async Task<LibrarianInvitationDto?> GetByInvitationCodeAsync(string invitationCode)
        {
            var invitation = await _repo.GetByInvitationCodeAsync(invitationCode);
            return invitation != null ? _mapper.Map<LibrarianInvitationDto>(invitation) : null;
        }
        public async Task<LibrarianInvitationDto> CreateAsync(CreateLibrarianInvitationDto dto)
        {
            var invitation = _mapper.Map<LibrarianInvitation>(dto);
            invitation.InvitationCode = GenerateInvitationCode();
            invitation.ExpiresAt = DateTime.UtcNow.AddDays(dto.ExpiryDays);
            var created = await _repo.CreateAsync(invitation);
            return _mapper.Map<LibrarianInvitationDto>(created);
        }
        public async Task<LibrarianInvitationDto> CreateAsync(CreateLibrarianInvitationDto dto, Guid tenantId, Guid createdBy)
        {
            var existingInvitation = await _repo.GetByEmailAsync(dto.Email, tenantId);
            if (existingInvitation != null && !existingInvitation.IsUsed && existingInvitation.ExpiresAt > DateTime.UtcNow)
                throw new Exception("An active invitation already exists for this email");
            var invitation = _mapper.Map<LibrarianInvitation>(dto);
            invitation.TenantId = tenantId;
            invitation.CreatedBy = createdBy;
            invitation.InvitationCode = GenerateInvitationCode();
            invitation.ExpiresAt = DateTime.UtcNow.AddDays(dto.ExpiryDays);
            invitation.CreatedDate = DateTime.UtcNow;
            var created = await _repo.CreateAsync(invitation);
            await SendInvitationEmail(created);
            return _mapper.Map<LibrarianInvitationDto>(created);
        }
        public async Task<LibrarianInvitationDto> UpdateAsync(UpdateLibrarianInvitationDto dto)
        {
            var existing = await _repo.GetByIdAsync(dto.Id)
                ?? throw new Exception("Librarian invitation not found");
            _mapper.Map(dto, existing);
            var updated = await _repo.UpdateAsync(existing);
            return _mapper.Map<LibrarianInvitationDto>(updated);
        }
        public async Task<LibrarianInvitationDto> UseInvitationAsync(UseInvitationDto dto)
        {
            var invitation = await _repo.GetByInvitationCodeAsync(dto.InvitationCode)
                ?? throw new Exception("Invalid invitation code");
            if (invitation.IsUsed)
                throw new Exception("Invitation has already been used");
            if (invitation.ExpiresAt <= DateTime.UtcNow)
                throw new Exception("Invitation has expired");
            invitation.IsUsed = true;
            invitation.UsedAt = DateTime.UtcNow;
            var updated = await _repo.UpdateAsync(invitation);
            return _mapper.Map<LibrarianInvitationDto>(updated);
        }
        public async Task<LibrarianInvitationDto> ResendInvitationAsync(ResendInvitationDto dto)
        {
            var invitation = await _repo.GetByIdAsync(dto.InvitationId)
                ?? throw new Exception("Librarian invitation not found");
            if (invitation.IsUsed)
                throw new Exception("Cannot resend a used invitation");
            invitation.InvitationCode = GenerateInvitationCode();
            invitation.ExpiresAt = DateTime.UtcNow.AddDays(dto.ExpiryDays);
            var updated = await _repo.UpdateAsync(invitation);
            return _mapper.Map<LibrarianInvitationDto>(updated);
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }
        public async Task<IEnumerable<LibrarianInvitationDto>> GetActiveInvitationsAsync(Guid tenantId)
        {
            var activeInvitations = await _repo.GetActiveInvitationsAsync(tenantId);
            return _mapper.Map<IEnumerable<LibrarianInvitationDto>>(activeInvitations);
        }
        public async Task<IEnumerable<LibrarianInvitationDto>> GetExpiredInvitationsAsync(Guid tenantId)
        {
            var expiredInvitations = await _repo.GetExpiredInvitationsAsync(tenantId);
            return _mapper.Map<IEnumerable<LibrarianInvitationDto>>(expiredInvitations);
        }
        private string GenerateInvitationCode()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 8)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
        private async Task SendInvitationEmail(LibrarianInvitation invitation)
        {
            try
            {
                var subject = "Librarian Invitation - Smart Library Management System";
                var message = $@"
                    <h3>Welcome to Smart Library Management System!</h3>
                    <p>Hello {invitation.Name},</p>
                    <p>You have been invited to join as a librarian. Click the button below to get started immediately!</p>
                    <div style='text-align: center; margin: 30px 0;'>
                        <a href='http:
                           style='background: #28a745; color: white; padding: 15px 30px; text-decoration: none; border-radius: 8px; display: inline-block; font-size: 16px; font-weight: bold;'>
                           🚀 Join as Librarian - One Click!
                        </a>
                    </div>
                    <div style='background: #f8f9fa; padding: 20px; border-radius: 8px; margin: 20px 0; border-left: 4px solid #007bff;'>
                        <h4 style='margin-top: 0; color: #007bff;'>📋 Your Login Credentials (for future logins):</h4>
                        <p><strong>Email:</strong> {invitation.Email}</p>
                        <p><strong>Password:</strong> LibraryPass123</p>
                        <p><strong>Library Code:</strong> [Will be provided after first login]</p>
                        <p style='font-size: 12px; color: #6c757d; margin-bottom: 0;'>💡 You can change your password in Profile Settings after logging in.</p>
                    </div>
                    <p><strong>⏰ Important:</strong> This invitation expires on {invitation.ExpiresAt:MMM dd, yyyy} at {invitation.ExpiresAt:HH:mm} UTC.</p>
                    <div style='background: #fff3cd; padding: 15px; border-radius: 5px; margin: 20px 0; border: 1px solid #ffeaa7;'>
                        <p style='margin: 0; font-size: 14px;'><strong>First Time:</strong> Click the green button above<br/>
                        <strong>Future Logins:</strong> Use the credentials provided above</p>
                    </div>
                    <p>If you have any questions, please contact your library administrator.</p>
                    <p>Best regards,<br/>Smart Library Management System</p>
                ";
                await _emailService.SendEmailAsync(invitation.Email, subject, message, invitation.Name);
            }
            catch (Exception ex)
            {
            }
        }
    }
}
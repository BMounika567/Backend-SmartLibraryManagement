using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class LibrarianInvitationRepository : ILibrarianInvitationRepository
    {
        private readonly ContextClass _context;
        public LibrarianInvitationRepository(ContextClass context)
        {
            _context = context;
        }
        public async Task<IEnumerable<LibrarianInvitation>> GetAllAsync()
        {
            return await _context.LibrarianInvitations
                .OrderByDescending(li => li.CreatedDate)
                .ToListAsync();
        }
        public async Task<IEnumerable<LibrarianInvitation>> GetAllAsync(Guid tenantId)
        {
            return await _context.LibrarianInvitations
                .Where(li => li.TenantId == tenantId)
                .OrderByDescending(li => li.CreatedDate)
                .ToListAsync();
        }
        public async Task<LibrarianInvitation?> GetByIdAsync(Guid id)
        {
            return await _context.LibrarianInvitations
                .FirstOrDefaultAsync(li => li.Id == id);
        }
        public async Task<LibrarianInvitation?> GetByInvitationCodeAsync(string invitationCode)
        {
            return await _context.LibrarianInvitations
                .FirstOrDefaultAsync(li => li.InvitationCode == invitationCode);
        }
        public async Task<LibrarianInvitation?> GetByEmailAsync(string email, Guid tenantId)
        {
            return await _context.LibrarianInvitations
                .FirstOrDefaultAsync(li => li.Email == email && li.TenantId == tenantId);
        }
        public async Task<LibrarianInvitation> CreateAsync(LibrarianInvitation invitation)
        {
            _context.LibrarianInvitations.Add(invitation);
            await _context.SaveChangesAsync();
            return invitation;
        }
        public async Task<LibrarianInvitation> UpdateAsync(LibrarianInvitation invitation)
        {
            _context.LibrarianInvitations.Update(invitation);
            await _context.SaveChangesAsync();
            return invitation;
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var invitation = await GetByIdAsync(id);
            if (invitation == null) return false;
            _context.LibrarianInvitations.Remove(invitation);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<LibrarianInvitation>> GetActiveInvitationsAsync(Guid tenantId)
        {
            return await _context.LibrarianInvitations
                .Where(li => li.TenantId == tenantId && 
                           !li.IsUsed && 
                           li.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(li => li.CreatedDate)
                .ToListAsync();
        }
        public async Task<IEnumerable<LibrarianInvitation>> GetExpiredInvitationsAsync(Guid tenantId)
        {
            return await _context.LibrarianInvitations
                .Where(li => li.TenantId == tenantId && 
                           !li.IsUsed && 
                           li.ExpiresAt <= DateTime.UtcNow)
                .OrderBy(li => li.ExpiresAt)
                .ToListAsync();
        }
    }
}
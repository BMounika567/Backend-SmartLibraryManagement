using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ContextClass _context;
        public UserRepository(ContextClass context)
        {
            _context = context;
        }
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }
        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _context.Users.FindAsync(id);
        }
        public async Task<User> CreateAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }
        public async Task<Library?> GetLibraryByDomainAsync(string domain)
        {
            return null;
        }
        public async Task<Library?> GetLibraryByCodeAsync(string code)
        {
            return await _context.Libraries.FirstOrDefaultAsync(l => l.Code == code && l.IsActive);
        }
        public async Task<User?> GetByEmailAndLibraryAsync(string email, Guid libraryId)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email && u.TenantId == libraryId);
        }
        public async Task<IEnumerable<User>> GetUsersByLibraryAsync(Guid libraryId)
        {
            return await _context.Users
                .Where(u => u.TenantId == libraryId && u.RejectionReason != "Account deleted by librarian")
                .OrderBy(u => u.Name)
                .ToListAsync();
        }
        public async Task<IEnumerable<User>> GetPendingApprovalUsersAsync(Guid libraryId)
        {
            return await _context.Users
                .Where(u => u.TenantId == libraryId && !u.IsApprovedByAdmin && string.IsNullOrEmpty(u.RejectionReason))
                .OrderBy(u => u.CreatedDate)
                .ToListAsync();
        }
        public async Task<User> ApproveUserAsync(Guid userId, Guid approvedBy)
        {
            var user = await _context.Users.FindAsync(userId)
                      ?? throw new Exception("User not found");
            user.IsApprovedByAdmin = true;
            user.ApprovedBy = approvedBy;
            user.ApprovedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task<User> RejectUserAsync(Guid userId, string reason, Guid rejectedBy)
        {
            var user = await _context.Users.FindAsync(userId)
                      ?? throw new Exception("User not found");
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task<User> UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task DeleteUserAsync(Guid userId, Guid deletedBy, Guid tenantId)
        {
            var user = await _context.Users.FindAsync(userId)
                      ?? throw new Exception("User not found");
            if (user.TenantId != tenantId)
                throw new Exception("User not found in this library");
            var activeIssues = await _context.BookIssues
                .Where(bi => bi.UserId == userId && bi.ReturnDate == null)
                .CountAsync();
            if (activeIssues > 0)
                throw new Exception($"Cannot delete user. User has {activeIssues} active book issues. Please return all books first.");
            user.UpdatedDate = DateTime.UtcNow;
            user.RejectionReason = "Account deleted by librarian";
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
    }
}
using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class LibraryRegistrationRepository : ILibraryRegistrationRepository
    {
        private readonly ContextClass _context;
        public LibraryRegistrationRepository(ContextClass context)
        {
            _context = context;
        }
        public async Task<LibraryRegistrationRequest> CreateAsync(LibraryRegistrationRequest request)
        {
            _context.LibraryRegistrationRequests.Add(request);
            await _context.SaveChangesAsync();
            return request;
        }
        public async Task<LibraryRegistrationRequest?> GetByIdAsync(Guid id)
        {
            return await _context.LibraryRegistrationRequests
                .Include(r => r.ApprovedByUser)
                .FirstOrDefaultAsync(r => r.Id == id);
        }
        public async Task<IEnumerable<LibraryRegistrationRequest>> GetPendingRequestsAsync()
        {
            return await _context.LibraryRegistrationRequests
                .Where(r => r.Status == RequestStatus.Pending)
                .OrderBy(r => r.CreatedDate)
                .ToListAsync();
        }
        public async Task<IEnumerable<LibraryRegistrationRequest>> GetAllAsync()
        {
            return await _context.LibraryRegistrationRequests
                .Include(r => r.ApprovedByUser)
                .OrderByDescending(r => r.CreatedDate)
                .ToListAsync();
        }
        public async Task<LibraryRegistrationRequest> UpdateAsync(LibraryRegistrationRequest request)
        {
            _context.LibraryRegistrationRequests.Update(request);
            await _context.SaveChangesAsync();
            return request;
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var request = await GetByIdAsync(id);
            if (request == null) return false;
            _context.LibraryRegistrationRequests.Remove(request);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
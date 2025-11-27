using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class LibraryRepository : ILibraryRepository
    {
        private readonly ContextClass _context;
        public LibraryRepository(ContextClass context)
        {
            _context = context;
        }
        public async Task<Library?> GetByIdAsync(Guid id)
        {
            return await _context.Libraries.FindAsync(id);
        }
        public async Task<Library?> GetByCodeAsync(string code)
        {
            return await _context.Libraries.FirstOrDefaultAsync(l => l.Code == code);
        }
        public async Task<IEnumerable<Library>> GetAllAsync()
        {
            return await _context.Libraries.Where(l => l.IsActive).ToListAsync();
        }
        public async Task<Library> CreateAsync(Library library)
        {
            _context.Libraries.Add(library);
            await _context.SaveChangesAsync();
            return library;
        }
        public async Task<Library> UpdateAsync(Library library)
        {
            _context.Libraries.Update(library);
            await _context.SaveChangesAsync();
            return library;
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var library = await _context.Libraries.FindAsync(id);
            if (library == null) return false;
            library.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> CodeExistsAsync(string code)
        {
            return await _context.Libraries.AnyAsync(l => l.Code == code);
        }
        public async Task<int> GetUserCountAsync(Guid libraryId)
        {
            return await _context.Users.CountAsync(u => u.TenantId == libraryId);
        }
        public async Task<int> GetBookCountAsync(Guid libraryId)
        {
            return await _context.Books.CountAsync(b => b.TenantId == libraryId);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class BookReservationRepository : IBookReservationRepository
    {
        private readonly ContextClass _context;
        public BookReservationRepository(ContextClass context)
        {
            _context = context;
        }
        public async Task<IEnumerable<BookReservation>> GetAllAsync()
        {
            return await _context.BookReservations
                .Include(br => br.User)
                .Include(br => br.Book)
                .OrderByDescending(br => br.ReservedDate)
                .ToListAsync();
        }
        public async Task<IEnumerable<BookReservation>> GetAllAsync(Guid tenantId)
        {
            return await _context.BookReservations
                .Include(br => br.User)
                .Include(br => br.Book)
                .Where(br => br.TenantId == tenantId)
                .OrderByDescending(br => br.ReservedDate)
                .ToListAsync();
        }
        public async Task<IEnumerable<BookReservation>> GetByUserIdAsync(Guid userId, Guid tenantId)
        {
            return await _context.BookReservations
                .Include(br => br.Book)
                .Where(br => br.UserId == userId && br.TenantId == tenantId)
                .OrderByDescending(br => br.ReservedDate)
                .ToListAsync();
        }
        public async Task<IEnumerable<BookReservation>> GetByBookIdAsync(Guid bookId, Guid tenantId)
        {
            var query = _context.BookReservations
                .Include(br => br.User)
                .Where(br => br.BookId == bookId);
            if (tenantId != Guid.Empty)
            {
                query = query.Where(br => br.TenantId == tenantId);
            }
            return await query
                .OrderBy(br => br.Priority)
                .ThenBy(br => br.ReservedDate)
                .ToListAsync();
        }
        public async Task<BookReservation?> GetByIdAsync(Guid id)
        {
            return await _context.BookReservations
                .Include(br => br.User)
                .Include(br => br.Book)
                .FirstOrDefaultAsync(br => br.Id == id);
        }
        public async Task<BookReservation> CreateAsync(BookReservation reservation)
        {
            _context.BookReservations.Add(reservation);
            await _context.SaveChangesAsync();
            return reservation;
        }
        public async Task<BookReservation> UpdateAsync(BookReservation reservation)
        {
            _context.BookReservations.Update(reservation);
            await _context.SaveChangesAsync();
            return reservation;
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var reservation = await GetByIdAsync(id);
            if (reservation == null) return false;
            _context.BookReservations.Remove(reservation);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<BookReservation>> GetActiveReservationsAsync(Guid tenantId)
        {
            return await _context.BookReservations
                .Include(br => br.User)
                .Include(br => br.Book)
                .Where(br => br.TenantId == tenantId && br.Status == "Pending")
                .OrderBy(br => br.ReservedDate)
                .ToListAsync();
        }
        public async Task<IEnumerable<BookReservation>> GetExpiredReservationsAsync(Guid tenantId)
        {
            return await _context.BookReservations
                .Include(br => br.User)
                .Include(br => br.Book)
                .Where(br => br.TenantId == tenantId && br.Status == "Cancelled")
                .OrderBy(br => br.ReservedDate)
                .ToListAsync();
        }
        public async Task<BookReservation?> GetActiveReservationByUserAndBookAsync(Guid userId, Guid bookId)
        {
            return await _context.BookReservations
                .FirstOrDefaultAsync(br => br.UserId == userId && 
                                         br.BookId == bookId && 
                                         br.Status == "Pending");
        }
    }
}
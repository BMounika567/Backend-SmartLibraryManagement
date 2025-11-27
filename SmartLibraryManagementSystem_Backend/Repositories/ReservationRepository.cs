using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly ContextClass _context;
        private readonly INotificationService _notificationService;
        public ReservationRepository(ContextClass context, INotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }
        public async Task<BookReservation> CreateReservationAsync(Guid bookId, Guid memberId, Guid tenantId, string? notes = null)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == bookId && b.TenantId == tenantId);
            if (book == null)
                throw new Exception("Book not found");
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == memberId && u.TenantId == tenantId);
            if (user == null)
                throw new Exception("User not found");
            if (await HasActiveReservationAsync(bookId, memberId, tenantId))
                throw new Exception("User already has an active reservation for this book");
            var reservation = new BookReservation
            {
                BookId = bookId,
                UserId = memberId,
                ReservedDate = DateTime.UtcNow,
                Status = "Pending",
                TenantId = tenantId,
                CreatedDate = DateTime.UtcNow
            };
            _context.BookReservations.Add(reservation);
            await _context.SaveChangesAsync();
            return reservation;
        }
        public async Task<BookReservation> CancelReservationAsync(Guid reservationId, Guid tenantId, string? reason = null)
        {
            var reservation = await _context.BookReservations
                .FirstOrDefaultAsync(r => r.Id == reservationId && r.TenantId == tenantId);
            if (reservation == null)
                throw new Exception("Reservation not found");
            if (reservation.Status != "Pending")
                throw new Exception("Only pending reservations can be cancelled");
            reservation.Status = "Cancelled";
            await _context.SaveChangesAsync();
            return reservation;
        }
        public async Task<BookReservation> FulfillReservationAsync(Guid reservationId, Guid tenantId)
        {
            var reservation = await _context.BookReservations
                .FirstOrDefaultAsync(r => r.Id == reservationId && r.TenantId == tenantId);
            if (reservation == null)
                throw new Exception("Reservation not found");
            if (reservation.Status != "Pending")
                throw new Exception("Only pending reservations can be fulfilled");
            reservation.Status = "Completed";
            reservation.PickupDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            var user = await _context.Users.FindAsync(reservation.UserId);
            var book = await _context.Books.FindAsync(reservation.BookId);
            if (user != null && book != null)
            {
                _ = Task.Run(async () => {
                    await _notificationService.SendReservationReadyAsync(
                        user.Email, 
                        user.Name, 
                        book.Title
                    );
                });
            }
            return reservation;
        }
        public async Task<IEnumerable<BookReservation>> GetMemberReservationsAsync(Guid memberId, Guid tenantId)
        {
            return await _context.BookReservations
                .Include(r => r.Book)
                .Include(r => r.User)
                .Where(r => r.UserId == memberId && r.TenantId == tenantId)
                .OrderByDescending(r => r.ReservedDate)
                .ToListAsync();
        }
        public async Task<IEnumerable<BookReservation>> GetBookReservationsAsync(Guid bookId, Guid tenantId)
        {
            return await _context.BookReservations
                .Include(r => r.Book)
                .Include(r => r.User)
                .Where(r => r.BookId == bookId && r.TenantId == tenantId)
                .OrderBy(r => r.ReservedDate)
                .ToListAsync();
        }
        public async Task<IEnumerable<BookReservation>> GetPendingReservationsAsync(Guid tenantId)
        {
            return await _context.BookReservations
                .Include(r => r.Book)
                .Include(r => r.User)
                .Where(r => r.Status == "Pending" && r.TenantId == tenantId)
                .OrderBy(r => r.ReservedDate)
                .ToListAsync();
        }
        public async Task<BookReservation?> GetReservationByIdAsync(Guid reservationId, Guid tenantId)
        {
            return await _context.BookReservations
                .Include(r => r.Book)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == reservationId && r.TenantId == tenantId);
        }
        public async Task<bool> HasActiveReservationAsync(Guid bookId, Guid memberId, Guid tenantId)
        {
            return await _context.BookReservations
                .AnyAsync(r => r.BookId == bookId && 
                              r.UserId == memberId && 
                              r.Status == "Pending" && 
                              r.TenantId == tenantId);
        }
    }
}
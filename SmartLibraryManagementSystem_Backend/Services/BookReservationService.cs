using AutoMapper;
using SmartLibraryManagementSystem_Backend.DTOs.BookReservation;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class BookReservationService : IBookReservationService
    {
        private readonly IBookReservationRepository _repo;
        private readonly IBookRepository _bookRepo;
        private readonly IUserRepository _userRepo;
        private readonly INotificationService _notificationService;
        private readonly IMapper _mapper;
        public BookReservationService(IBookReservationRepository repo, IBookRepository bookRepo, IUserRepository userRepo, INotificationService notificationService, IMapper mapper)
        {
            _repo = repo;
            _bookRepo = bookRepo;
            _userRepo = userRepo;
            _notificationService = notificationService;
            _mapper = mapper;
        }
        public async Task<IEnumerable<BookReservationDto>> GetAllAsync()
        {
            var reservations = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<BookReservationDto>>(reservations);
        }
        public async Task<IEnumerable<BookReservationDto>> GetAllAsync(Guid tenantId)
        {
            var reservations = await _repo.GetAllAsync(tenantId);
            return _mapper.Map<IEnumerable<BookReservationDto>>(reservations);
        }
        public async Task<IEnumerable<BookReservationDto>> GetByUserIdAsync(Guid userId, Guid tenantId)
        {
            var reservations = await _repo.GetByUserIdAsync(userId, tenantId);
            return _mapper.Map<IEnumerable<BookReservationDto>>(reservations);
        }
        public async Task<IEnumerable<BookReservationDto>> GetByBookIdAsync(Guid bookId, Guid tenantId)
        {
            var reservations = await _repo.GetByBookIdAsync(bookId, tenantId);
            return _mapper.Map<IEnumerable<BookReservationDto>>(reservations);
        }
        public async Task<BookReservationDto> GetByIdAsync(Guid id)
        {
            var reservation = await _repo.GetByIdAsync(id)
                ?? throw new Exception("Reservation not found");
            return _mapper.Map<BookReservationDto>(reservation);
        }
        public async Task<BookReservationDto> CreateAsync(CreateBookReservationDto dto)
        {
            var reservation = _mapper.Map<BookReservation>(dto);
            reservation.ReservedDate = DateTime.UtcNow;
            reservation.Status = "Pending";
            var created = await _repo.CreateAsync(reservation);
            return _mapper.Map<BookReservationDto>(created);
        }
        public async Task<BookReservationDto> CreateAsync(CreateBookReservationDto dto, Guid tenantId)
        {
            var user = await _userRepo.GetByIdAsync(dto.UserId);
            if (user == null)
                throw new Exception("User not found");
            var book = await _bookRepo.GetByIdAsync(dto.BookId);
            if (book == null)
                throw new Exception("Book not found");
            var existingReservation = await _repo.GetActiveReservationByUserAndBookAsync(dto.UserId, dto.BookId);
            if (existingReservation != null)
                throw new Exception("User already has a pending reservation for this book");
            if (book.AvailableCopies <= 0)
            {
                var existingReservations = await _repo.GetByBookIdAsync(dto.BookId, tenantId);
                var nextPriority = existingReservations.Where(r => r.Status == "Pending").Count() + 1;
                var reservation = _mapper.Map<BookReservation>(dto);
                reservation.TenantId = tenantId;
                reservation.ReservedDate = DateTime.UtcNow;
                reservation.Status = "Pending";
                reservation.Priority = nextPriority;
                reservation.CreatedDate = DateTime.UtcNow;
                var created = await _repo.CreateAsync(reservation);
                return _mapper.Map<BookReservationDto>(created);
            }
            else
            {
                throw new Exception("Book is currently available. No reservation needed.");
            }
        }
        public async Task<BookReservationDto> UpdateAsync(UpdateBookReservationDto dto)
        {
            var existing = await _repo.GetByIdAsync(dto.Id)
                ?? throw new Exception("Reservation not found");
            _mapper.Map(dto, existing);
            var updated = await _repo.UpdateAsync(existing);
            return _mapper.Map<BookReservationDto>(updated);
        }
        public async Task<BookReservationDto> CompleteReservationAsync(CompleteReservationDto dto)
        {
            var reservation = await _repo.GetByIdAsync(dto.ReservationId)
                ?? throw new Exception("Reservation not found");
            if (reservation.Status != "Pending")
                throw new Exception("Only pending reservations can be completed");
            reservation.Status = "Completed";
            reservation.PickupDate = dto.PickupDate ?? DateTime.UtcNow;
            var updated = await _repo.UpdateAsync(reservation);
            return _mapper.Map<BookReservationDto>(updated);
        }
        public async Task<BookReservationDto> CancelReservationAsync(CancelReservationDto dto)
        {
            var reservation = await _repo.GetByIdAsync(dto.ReservationId)
                ?? throw new Exception("Reservation not found");
            if (reservation.Status != "Pending")
                throw new Exception("Only pending reservations can be cancelled");
            reservation.Status = "Cancelled";
            var updated = await _repo.UpdateAsync(reservation);
            return _mapper.Map<BookReservationDto>(updated);
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }
        public async Task<IEnumerable<BookReservationDto>> GetActiveReservationsAsync(Guid tenantId)
        {
            var activeReservations = await _repo.GetActiveReservationsAsync(tenantId);
            return _mapper.Map<IEnumerable<BookReservationDto>>(activeReservations);
        }
        public async Task<IEnumerable<BookReservationDto>> GetCancelledReservationsAsync(Guid tenantId)
        {
            var cancelledReservations = await _repo.GetExpiredReservationsAsync(tenantId);
            return _mapper.Map<IEnumerable<BookReservationDto>>(cancelledReservations);
        }
        public async Task<BookReservationDto> NotifyAvailableAsync(Guid reservationId, NotifyAvailableDto dto, Guid librarianId)
        {
            var reservation = await _repo.GetByIdAsync(reservationId)
                ?? throw new Exception("Reservation not found");
            if (reservation.Status != "Pending")
                throw new Exception("Only pending reservations can be notified");
            reservation.Status = "Available";
            reservation.NotifiedDate = DateTime.UtcNow;
            reservation.PickupDeadline = DateTime.UtcNow.AddDays(3);
            reservation.LibrarianNotes = dto.LibrarianNotes;
            var updated = await _repo.UpdateAsync(reservation);
            try
            {
                await _notificationService.SendReservationAvailableNotificationAsync(
                    reservation.UserId, 
                    reservation.BookId, 
                    reservation.PickupDeadline.Value
                );
            }
            catch (Exception ex)
            {
            }
            return _mapper.Map<BookReservationDto>(updated);
        }
        public async Task<BookReservationDto?> AutoNotifyAvailableAsync(Guid bookId)
        {
            var reservations = await _repo.GetByBookIdAsync(bookId, Guid.Empty);
            var firstPendingReservation = reservations
                .Where(r => r.Status == "Pending")
                .OrderBy(r => r.Priority)
                .ThenBy(r => r.ReservedDate)
                .FirstOrDefault();
            if (firstPendingReservation == null)
                return null;
            var book = await _bookRepo.GetByIdAsync(bookId);
            if (book == null || book.AvailableCopies <= 0)
                return null;
            var notifyDto = new NotifyAvailableDto
            {
                LibrarianNotes = "Automatically notified when book became available"
            };
            return await NotifyAvailableAsync(firstPendingReservation.Id, notifyDto, Guid.Empty);
        }
        public async Task<BookReservationDto> CompletePickupAsync(Guid reservationId, Guid librarianId)
        {
            var reservation = await _repo.GetByIdAsync(reservationId)
                ?? throw new Exception("Reservation not found");
            if (reservation.Status != "Available")
                throw new Exception("Only available reservations can be completed");
            reservation.Status = "Completed";
            reservation.PickupDate = DateTime.UtcNow;
            var updated = await _repo.UpdateAsync(reservation);
            return _mapper.Map<BookReservationDto>(updated);
        }
    }
}
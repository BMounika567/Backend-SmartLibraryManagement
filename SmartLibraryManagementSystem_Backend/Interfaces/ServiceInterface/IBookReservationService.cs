using SmartLibraryManagementSystem_Backend.DTOs.BookReservation;
namespace SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface
{
    public interface IBookReservationService
    {
        Task<IEnumerable<BookReservationDto>> GetAllAsync();
        Task<IEnumerable<BookReservationDto>> GetAllAsync(Guid tenantId);
        Task<IEnumerable<BookReservationDto>> GetByUserIdAsync(Guid userId, Guid tenantId);
        Task<IEnumerable<BookReservationDto>> GetByBookIdAsync(Guid bookId, Guid tenantId);
        Task<BookReservationDto> GetByIdAsync(Guid id);
        Task<BookReservationDto> CreateAsync(CreateBookReservationDto dto);
        Task<BookReservationDto> CreateAsync(CreateBookReservationDto dto, Guid tenantId);
        Task<BookReservationDto> UpdateAsync(UpdateBookReservationDto dto);
        Task<BookReservationDto> CompleteReservationAsync(CompleteReservationDto dto);
        Task<BookReservationDto> CancelReservationAsync(CancelReservationDto dto);
        Task<BookReservationDto> NotifyAvailableAsync(Guid reservationId, NotifyAvailableDto dto, Guid librarianId);
        Task<BookReservationDto?> AutoNotifyAvailableAsync(Guid bookId);
        Task<BookReservationDto> CompletePickupAsync(Guid reservationId, Guid librarianId);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<BookReservationDto>> GetActiveReservationsAsync(Guid tenantId);
        Task<IEnumerable<BookReservationDto>> GetCancelledReservationsAsync(Guid tenantId);
    }
}
using SmartLibraryManagementSystem_Backend.DTOs.BookCopy;
namespace SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface
{
    public interface IBookCopyService
    {
        Task<IEnumerable<BookCopyDto>> GetAllAsync();
        Task<IEnumerable<BookCopyDto>> GetAllAsync(Guid tenantId);
        Task<IEnumerable<BookCopyDto>> GetByBookIdAsync(Guid bookId, Guid tenantId);
        Task<BookCopyDto> GetByIdAsync(Guid id);
        Task<BookCopyDto?> GetByBarcodeAsync(string barcode, Guid tenantId);
        Task<BookCopyDto?> GetByQRCodeAsync(string qrCode, Guid tenantId);
        Task<BookCopyDto> CreateAsync(CreateBookCopyDto dto);
        Task<BookCopyDto> CreateAsync(CreateBookCopyDto dto, Guid tenantId);
        Task<List<BookCopyDto>> CreateMultipleAsync(CreateMultipleBookCopiesDto dto, Guid tenantId);
        Task<BookCopyDto> UpdateAsync(UpdateBookCopyDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
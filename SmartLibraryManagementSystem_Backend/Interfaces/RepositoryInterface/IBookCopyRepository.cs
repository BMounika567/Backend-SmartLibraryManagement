using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface
{
    public interface IBookCopyRepository
    {
        Task<IEnumerable<BookCopy>> GetAllAsync();
        Task<IEnumerable<BookCopy>> GetAllAsync(Guid tenantId);
        Task<IEnumerable<BookCopy>> GetByBookIdAsync(Guid bookId, Guid tenantId);
        Task<BookCopy?> GetByIdAsync(Guid id);
        Task<BookCopy?> GetByBarcodeAsync(string barcode, Guid tenantId);
        Task<BookCopy?> GetByQRCodeAsync(string qrCode, Guid tenantId);
        Task<BookCopy> CreateAsync(BookCopy bookCopy);
        Task<List<BookCopy>> CreateMultipleAsync(Guid bookId, int numberOfCopies, Guid tenantId);
        Task<BookCopy> UpdateAsync(BookCopy bookCopy);
        Task<bool> DeleteAsync(Guid id);
    }
}
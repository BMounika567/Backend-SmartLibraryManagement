using AutoMapper;
using SmartLibraryManagementSystem_Backend.DTOs.BookCopy;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class BookCopyService : IBookCopyService
    {
        private readonly IBookCopyRepository _repo;
        private readonly IBookRepository _bookRepo;
        private readonly IMapper _mapper;
        public BookCopyService(IBookCopyRepository repo, IBookRepository bookRepo, IMapper mapper)
        {
            _repo = repo;
            _bookRepo = bookRepo;
            _mapper = mapper;
        }
        public async Task<IEnumerable<BookCopyDto>> GetAllAsync()
        {
            var bookCopies = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<BookCopyDto>>(bookCopies);
        }
        public async Task<IEnumerable<BookCopyDto>> GetAllAsync(Guid tenantId)
        {
            var bookCopies = await _repo.GetAllAsync(tenantId);
            return _mapper.Map<IEnumerable<BookCopyDto>>(bookCopies);
        }
        public async Task<IEnumerable<BookCopyDto>> GetByBookIdAsync(Guid bookId, Guid tenantId)
        {
            var bookCopies = await _repo.GetByBookIdAsync(bookId, tenantId);
            return _mapper.Map<IEnumerable<BookCopyDto>>(bookCopies);
        }
        public async Task<BookCopyDto> GetByIdAsync(Guid id)
        {
            var bookCopy = await _repo.GetByIdAsync(id)
                ?? throw new Exception("Book copy not found");
            return _mapper.Map<BookCopyDto>(bookCopy);
        }
        public async Task<BookCopyDto?> GetByBarcodeAsync(string barcode, Guid tenantId)
        {
            var bookCopy = await _repo.GetByBarcodeAsync(barcode, tenantId);
            return bookCopy != null ? _mapper.Map<BookCopyDto>(bookCopy) : null;
        }
        public async Task<BookCopyDto?> GetByQRCodeAsync(string qrCode, Guid tenantId)
        {
            var bookCopy = await _repo.GetByQRCodeAsync(qrCode, tenantId);
            return bookCopy != null ? _mapper.Map<BookCopyDto>(bookCopy) : null;
        }
        public async Task<BookCopyDto> CreateAsync(CreateBookCopyDto dto)
        {
            var bookCopy = _mapper.Map<BookCopy>(dto);
            var created = await _repo.CreateAsync(bookCopy);
            return _mapper.Map<BookCopyDto>(created);
        }
        public async Task<BookCopyDto> CreateAsync(CreateBookCopyDto dto, Guid tenantId)
        {
            var book = await _bookRepo.GetByIdAsync(dto.BookId);
            if (book == null)
                throw new Exception("Book not found");
            var bookCopy = _mapper.Map<BookCopy>(dto);
            bookCopy.TenantId = tenantId;
            bookCopy.CreatedDate = DateTime.UtcNow;
            bookCopy.Status = BookCopyStatus.Available;
            bookCopy.IsActive = true;
            var created = await _repo.CreateAsync(bookCopy);
            return _mapper.Map<BookCopyDto>(created);
        }
        public async Task<List<BookCopyDto>> CreateMultipleAsync(CreateMultipleBookCopiesDto dto, Guid tenantId)
        {
            var bookCopies = await _repo.CreateMultipleAsync(dto.BookId, dto.NumberOfCopies, tenantId);
            return _mapper.Map<List<BookCopyDto>>(bookCopies);
        }
        public async Task<BookCopyDto> UpdateAsync(UpdateBookCopyDto dto)
        {
            var existing = await _repo.GetByIdAsync(dto.Id)
                ?? throw new Exception("Book copy not found");
            _mapper.Map(dto, existing);
            var updated = await _repo.UpdateAsync(existing);
            return _mapper.Map<BookCopyDto>(updated);
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }
    }
}
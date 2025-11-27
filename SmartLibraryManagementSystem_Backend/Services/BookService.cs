using AutoMapper;
using SmartLibraryManagementSystem_Backend.DTOs.Book;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repo;
        private readonly IBookCategoryRepository _categoryRepo;
        private readonly IBookCopyRepository _bookCopyRepo;
        private readonly IMapper _mapper;
        public BookService(IBookRepository repo, IBookCategoryRepository categoryRepo, IBookCopyRepository bookCopyRepo, IMapper mapper)
        {
            _repo = repo;
            _categoryRepo = categoryRepo;
            _bookCopyRepo = bookCopyRepo;
            _mapper = mapper;
        }
        public async Task<IEnumerable<BookDto>> GetAllAsync()
        {
            var books = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<BookDto>>(books);
        }
        public async Task<BookDto> GetByIdAsync(Guid id)
        {
            var book = await _repo.GetByIdAsync(id)
                ?? throw new Exception("Book not found");
            return _mapper.Map<BookDto>(book);
        }
        public async Task<BookDto> CreateAsync(CreateBookDto dto)
        {
            var book = _mapper.Map<Book>(dto);
            book.AvailableCopies = dto.TotalCopies;
            var created = await _repo.CreateAsync(book);
            return _mapper.Map<BookDto>(created);
        }
        public async Task<BookDto> CreateAsync(CreateBookDto dto, Guid tenantId)
        {
            if (await _repo.GetByISBNAsync(dto.ISBN) != null)
                throw new Exception("ISBN already exists");
            var category = await _categoryRepo.GetByIdAsync(dto.CategoryId);
            if (category == null)
                throw new Exception("Category not found");
            var book = _mapper.Map<Book>(dto);
            book.AvailableCopies = dto.TotalCopies;
            book.Language = dto.Language ?? "English";
            book.TenantId = tenantId;
            book.CreatedDate = DateTime.UtcNow;
            book.IsActive = true;
            book.IssueCount = 0;
            var created = await _repo.CreateAsync(book);
            for (int i = 1; i <= dto.TotalCopies; i++)
            {
                var bookCopy = new BookCopy
                {
                    Id = Guid.NewGuid(),
                    BookId = created.Id,
                    CopyNumber = i,
                    Barcode = $"{created.ISBN}-{i:D3}",
                    QRCode = $"{created.ISBN}-{i:D3}",
                    Status = BookCopyStatus.Available,
                    Condition = "Good",
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true,
                    IssueCount = 0
                };
                await _bookCopyRepo.CreateAsync(bookCopy);
            }
            return _mapper.Map<BookDto>(created);
        }
        public async Task<IEnumerable<BookDto>> GetAllAsync(Guid tenantId)
        {
            var books = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<BookDto>>(books);
        }
        public async Task<BookDto> UpdateAsync(UpdateBookDto dto)
        {
            var existing = await _repo.GetByIdAsync(dto.Id)
                ?? throw new Exception("Book not found");
            var oldTotalCopies = existing.TotalCopies;
            var oldAvailableCopies = existing.AvailableCopies;
            var copyDifference = dto.TotalCopies - oldTotalCopies;
            _mapper.Map(dto, existing);
            existing.AvailableCopies = oldAvailableCopies + copyDifference;
            if (existing.AvailableCopies < 0)
                throw new Exception("Cannot reduce copies below the number of issued books");
            var updated = await _repo.UpdateAsync(existing);
            if (copyDifference > 0)
            {
                var existingCopies = await _bookCopyRepo.GetByBookIdAsync(existing.Id, existing.TenantId);
                var maxCopyNumber = existingCopies.Any() ? existingCopies.Max(c => c.CopyNumber) : 0;
                for (int i = 1; i <= copyDifference; i++)
                {
                    var newCopyNumber = maxCopyNumber + i;
                    var bookCopy = new BookCopy
                    {
                        Id = Guid.NewGuid(),
                        BookId = existing.Id,
                        CopyNumber = newCopyNumber,
                        Barcode = $"{existing.ISBN}-{newCopyNumber:D3}",
                        QRCode = $"{existing.ISBN}-{newCopyNumber:D3}",
                        Status = BookCopyStatus.Available,
                        Condition = "Good",
                        CreatedDate = DateTime.UtcNow,
                        IsActive = true,
                        IssueCount = 0,
                        TenantId = existing.TenantId
                    };
                    await _bookCopyRepo.CreateAsync(bookCopy);
                }
            }
            else if (copyDifference < 0)
            {
                var existingCopies = await _bookCopyRepo.GetByBookIdAsync(existing.Id, existing.TenantId);
                var availableCopies = existingCopies
                    .Where(c => c.Status == BookCopyStatus.Available)
                    .OrderByDescending(c => c.CopyNumber)
                    .Take(Math.Abs(copyDifference))
                    .ToList();
                if (availableCopies.Count < Math.Abs(copyDifference))
                    throw new Exception("Cannot reduce copies: not enough available copies to remove");
                foreach (var copy in availableCopies)
                {
                    await _bookCopyRepo.DeleteAsync(copy.Id);
                }
            }
            return _mapper.Map<BookDto>(updated);
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }
    }
}
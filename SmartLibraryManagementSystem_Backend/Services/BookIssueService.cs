using AutoMapper;
using SmartLibraryManagementSystem_Backend.DTOs.BookIssue;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class BookIssueService : IBookIssueService
    {
        private readonly IBookIssueRepository _repo;
        private readonly IBookCopyRepository _bookCopyRepo;
        private readonly IUserRepository _userRepo;
        private readonly IBookRepository _bookRepo;
        private readonly IMapper _mapper;
        public BookIssueService(IBookIssueRepository repo, IBookCopyRepository bookCopyRepo, IUserRepository userRepo, IBookRepository bookRepo, IMapper mapper)
        {
            _repo = repo;
            _bookCopyRepo = bookCopyRepo;
            _userRepo = userRepo;
            _bookRepo = bookRepo;
            _mapper = mapper;
        }
        public async Task<IEnumerable<BookIssueDto>> GetAllAsync()
        {
            var bookIssues = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<BookIssueDto>>(bookIssues);
        }
        public async Task<IEnumerable<BookIssueDto>> GetAllAsync(Guid tenantId)
        {
            var bookIssues = await _repo.GetAllAsync(tenantId);
            return _mapper.Map<IEnumerable<BookIssueDto>>(bookIssues);
        }
        public async Task<IEnumerable<BookIssueDto>> GetByUserIdAsync(Guid userId, Guid tenantId)
        {
            var bookIssues = await _repo.GetByUserIdAsync(userId, tenantId);
            return _mapper.Map<IEnumerable<BookIssueDto>>(bookIssues);
        }
        public async Task<BookIssueDto> GetByIdAsync(Guid id)
        {
            var bookIssue = await _repo.GetByIdAsync(id)
                ?? throw new Exception("Book issue not found");
            return _mapper.Map<BookIssueDto>(bookIssue);
        }
        public async Task<BookIssueDto> CreateAsync(CreateBookIssueDto dto)
        {
            var bookIssue = _mapper.Map<BookIssue>(dto);
            bookIssue.IssueDate = DateTime.UtcNow;
            var created = await _repo.CreateAsync(bookIssue);
            return _mapper.Map<BookIssueDto>(created);
        }
        public async Task<BookIssueDto> CreateAsync(CreateBookIssueDto dto, Guid tenantId, string issueType = "Direct")
        {
            var user = await _userRepo.GetByIdAsync(dto.UserId);
            if (user == null)
                throw new Exception("User not found");
            var bookCopy = await _bookCopyRepo.GetByIdAsync(dto.BookCopyId);
            if (bookCopy == null)
                throw new Exception("Book copy not found");
            if (bookCopy.Status != BookCopyStatus.Available)
                throw new Exception("Book copy is not available for issue");
            var existingIssue = await _repo.GetActiveIssueByBookCopyIdAsync(dto.BookCopyId);
            if (existingIssue != null)
                throw new Exception("Book copy is already issued");
            var bookIssue = _mapper.Map<BookIssue>(dto);
            bookIssue.TenantId = tenantId;
            bookIssue.IssueDate = DateTime.UtcNow;
            bookIssue.CreatedDate = DateTime.UtcNow;
            bookIssue.IssueType = issueType;
            bookCopy.Status = BookCopyStatus.Issued;
            await _bookCopyRepo.UpdateAsync(bookCopy);
            var book = await _bookRepo.GetByIdAsync(bookCopy.BookId);
            if (book != null)
            {
                book.AvailableCopies = Math.Max(0, book.AvailableCopies - 1);
                await _bookRepo.UpdateAsync(book);
            }
            var created = await _repo.CreateAsync(bookIssue);
            return _mapper.Map<BookIssueDto>(created);
        }
        public async Task<BookIssueDto> IssueBookByBarcodeAsync(IssueBookByBarcodeDto dto, Guid tenantId)
        {
            var bookCopy = await _bookCopyRepo.GetByBarcodeAsync(dto.Barcode, tenantId);
            if (bookCopy == null)
                throw new Exception("Book copy not found with the provided barcode");
            var createDto = new CreateBookIssueDto
            {
                UserId = dto.UserId,
                BookCopyId = bookCopy.Id,
                DueDate = dto.DueDate,
                Notes = dto.Notes
            };
            return await CreateAsync(createDto, tenantId);
        }
        public async Task<BookIssueDto> ReturnBookAsync(ReturnBookDto dto)
        {
            var bookIssue = await _repo.GetByIdAsync(dto.BookIssueId)
                ?? throw new Exception("Book issue not found");
            if (bookIssue.ReturnDate != null)
                throw new Exception("Book has already been returned");
            bookIssue.ReturnDate = dto.ReturnDate ?? DateTime.UtcNow;
            bookIssue.IsReturned = true;
            var bookCopy = await _bookCopyRepo.GetByIdAsync(bookIssue.BookCopyId);
            if (bookCopy != null)
            {
                bookCopy.Status = BookCopyStatus.Available;
                await _bookCopyRepo.UpdateAsync(bookCopy);
                var book = await _bookRepo.GetByIdAsync(bookCopy.BookId);
                if (book != null)
                {
                    book.AvailableCopies = book.AvailableCopies + 1;
                    await _bookRepo.UpdateAsync(book);
                }
            }
            var updated = await _repo.UpdateAsync(bookIssue);
            return _mapper.Map<BookIssueDto>(updated);
        }
        public async Task<BookIssueDto> UpdateAsync(UpdateBookIssueDto dto)
        {
            var existing = await _repo.GetByIdAsync(dto.Id)
                ?? throw new Exception("Book issue not found");
            _mapper.Map(dto, existing);
            var updated = await _repo.UpdateAsync(existing);
            return _mapper.Map<BookIssueDto>(updated);
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }
        public async Task<IEnumerable<BookIssueDto>> GetOverdueIssuesAsync(Guid tenantId)
        {
            var overdueIssues = await _repo.GetOverdueIssuesAsync(tenantId);
            return _mapper.Map<IEnumerable<BookIssueDto>>(overdueIssues);
        }
        public async Task<IEnumerable<BookIssueDto>> GetActiveIssuesAsync(Guid tenantId)
        {
            var activeIssues = await _repo.GetActiveIssuesAsync(tenantId);
            return _mapper.Map<IEnumerable<BookIssueDto>>(activeIssues);
        }
        public async Task<object> GetUserStatisticsAsync(Guid userId, Guid tenantId)
        {
            var userIssues = await _repo.GetByUserIdAsync(userId, tenantId);
            var currentDate = DateTime.UtcNow;
            var activeIssues = userIssues.Where(i => !i.IsReturned).ToList();
            var dueSoon = activeIssues.Where(i => i.DueDate <= currentDate.AddDays(3)).Count();
            var overdue = activeIssues.Where(i => i.DueDate < currentDate).ToList();
            var totalFines = overdue.Sum(i => Math.Max(0, (currentDate - i.DueDate).Days) * 1.0);
            return new
            {
                BooksIssued = activeIssues.Count,
                DueSoon = dueSoon,
                TotalFines = totalFines,
                OverdueBooks = overdue.Count,
                TotalBooksEverIssued = userIssues.Count()
            };
        }
    }
}
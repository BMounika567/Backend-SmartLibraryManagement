using SmartLibraryManagementSystem_Backend.DTOs.BookReturnRequest;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class BookReturnRequestService : IBookReturnRequestService
    {
        private readonly IBookReturnRequestRepository _bookReturnRequestRepository;
        private readonly IBookIssueRepository _bookIssueRepository;
        public BookReturnRequestService(
            IBookReturnRequestRepository bookReturnRequestRepository,
            IBookIssueRepository bookIssueRepository)
        {
            _bookReturnRequestRepository = bookReturnRequestRepository;
            _bookIssueRepository = bookIssueRepository;
        }
        public async Task<IEnumerable<BookReturnRequestDto>> GetAllAsync(Guid tenantId)
        {
            var requests = await _bookReturnRequestRepository.GetAllAsync(tenantId);
            return requests.Select(MapToDto);
        }
        public async Task<BookReturnRequestDto?> GetByIdAsync(Guid id)
        {
            var request = await _bookReturnRequestRepository.GetByIdAsync(id);
            return request != null ? MapToDto(request) : null;
        }
        public async Task<IEnumerable<BookReturnRequestDto>> GetByUserIdAsync(Guid userId, Guid tenantId)
        {
            var requests = await _bookReturnRequestRepository.GetByUserIdAsync(userId, tenantId);
            return requests.Select(MapToDto);
        }
        public async Task<BookReturnRequestDto> CreateAsync(CreateBookReturnRequestDto dto, Guid userId, Guid tenantId)
        {
            var bookIssue = await _bookIssueRepository.GetByIdAsync(dto.BookIssueId);
            if (bookIssue == null)
                throw new Exception("Book issue not found");
            if (bookIssue.UserId != userId)
                throw new Exception("You can only request return for your own issued books");
            if (bookIssue.ReturnDate.HasValue)
                throw new Exception("This book has already been returned");
            var hasActiveRequest = await _bookReturnRequestRepository.HasActiveRequestAsync(dto.BookIssueId, tenantId);
            if (hasActiveRequest)
                throw new Exception("There is already an active return request for this book");
            var returnRequest = new BookReturnRequest
            {
                Id = Guid.NewGuid(),
                BookIssueId = dto.BookIssueId,
                UserId = userId,
                TenantId = tenantId,
                RequestDate = DateTime.UtcNow,
                Status = BookReturnRequestStatus.Pending,
                CreatedDate = DateTime.UtcNow
            };
            var createdRequest = await _bookReturnRequestRepository.CreateAsync(returnRequest);
            var result = await _bookReturnRequestRepository.GetByIdAsync(createdRequest.Id);
            return MapToDto(result!);
        }
        public async Task<BookReturnRequestDto> ProcessAsync(Guid id, ProcessReturnRequestDto dto, Guid librarianId)
        {
            var request = await _bookReturnRequestRepository.GetByIdAsync(id);
            if (request == null)
                throw new Exception("Return request not found");
            if (request.Status != BookReturnRequestStatus.Pending)
                throw new Exception("Only pending requests can be processed");
            if (dto.Approve)
            {
                request.Status = BookReturnRequestStatus.Approved;
                request.ApprovalDate = DateTime.UtcNow;
                request.ApprovedByLibrarianId = librarianId;
                request.LibrarianNotes = dto.LibrarianNotes;
                var bookIssue = await _bookIssueRepository.GetByIdAsync(request.BookIssueId);
                if (bookIssue != null)
                {
                    bookIssue.ReturnDate = DateTime.UtcNow;
                    await _bookIssueRepository.UpdateAsync(bookIssue);
                }
                request.Status = BookReturnRequestStatus.Completed;
                request.ReturnDate = DateTime.UtcNow;
            }
            else
            {
                request.Status = BookReturnRequestStatus.Rejected;
                request.LibrarianNotes = dto.LibrarianNotes;
                request.ApprovedByLibrarianId = librarianId;
            }
            var updatedRequest = await _bookReturnRequestRepository.UpdateAsync(request);
            return MapToDto(updatedRequest);
        }
        private BookReturnRequestDto MapToDto(BookReturnRequest request)
        {
            return new BookReturnRequestDto
            {
                Id = request.Id,
                BookIssueId = request.BookIssueId,
                BookTitle = request.BookIssue?.BookCopy?.Book?.Title ?? "",
                BookAuthor = request.BookIssue?.BookCopy?.Book?.Author ?? "",
                UserId = request.UserId,
                UserName = request.User?.Name ?? "",
                UserEmail = request.User?.Email ?? "",
                RequestDate = request.RequestDate,
                Status = request.Status.ToString(),
                ApprovalDate = request.ApprovalDate,
                ApprovedByLibrarianName = request.ApprovedByLibrarian?.Name,
                LibrarianNotes = request.LibrarianNotes,
                ReturnDate = request.ReturnDate,
                FineAmount = request.FineAmount,
                IssueDate = request.BookIssue?.IssueDate ?? DateTime.MinValue,
                DueDate = request.BookIssue?.DueDate ?? DateTime.MinValue
            };
        }
    }
}
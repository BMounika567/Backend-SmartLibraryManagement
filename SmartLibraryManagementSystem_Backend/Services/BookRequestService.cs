using AutoMapper;
using SmartLibraryManagementSystem_Backend.DTOs.BookRequest;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class BookRequestService : IBookRequestService
    {
        private readonly IBookRequestRepository _bookRequestRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IBookIssueService _bookIssueService;
        private readonly IMapper _mapper;
        public BookRequestService(
            IBookRequestRepository bookRequestRepository,
            IBookRepository bookRepository,
            IBookIssueService bookIssueService,
            IMapper mapper)
        {
            _bookRequestRepository = bookRequestRepository;
            _bookRepository = bookRepository;
            _bookIssueService = bookIssueService;
            _mapper = mapper;
        }
        public async Task<IEnumerable<BookRequestDto>> GetAllAsync(Guid tenantId)
        {
            var requests = await _bookRequestRepository.GetAllAsync(tenantId);
            return requests.Select(MapToDto);
        }
        public async Task<IEnumerable<BookRequestDto>> GetByUserIdAsync(Guid userId, Guid tenantId)
        {
            var requests = await _bookRequestRepository.GetByUserIdAsync(userId, tenantId);
            return requests.Select(MapToDto);
        }
        public async Task<BookRequestDto?> GetByIdAsync(Guid id)
        {
            var request = await _bookRequestRepository.GetByIdAsync(id);
            return request != null ? MapToDto(request) : null;
        }
        public async Task<BookRequestDto> CreateAsync(CreateBookRequestDto dto, Guid userId, Guid tenantId)
        {
            var book = await _bookRepository.GetByIdAsync(dto.BookId);
            if (book == null)
                throw new Exception("Book not found");
            if (book.AvailableCopies <= 0)
                throw new Exception("Book is not available");
            var hasActiveRequest = await _bookRequestRepository.HasActiveRequestAsync(userId, dto.BookId, tenantId);
            if (hasActiveRequest)
                throw new Exception("You already have an active request for this book");
            var bookRequest = new BookRequest
            {
                Id = Guid.NewGuid(),
                BookId = dto.BookId,
                UserId = userId,
                TenantId = tenantId,
                RequestDate = DateTime.UtcNow,
                Status = BookRequestStatus.Pending
            };
            book.AvailableCopies = Math.Max(0, book.AvailableCopies - 1);
            await _bookRepository.UpdateAsync(book);
            var createdRequest = await _bookRequestRepository.CreateAsync(bookRequest);
            var result = await _bookRequestRepository.GetByIdAsync(createdRequest.Id);
            return MapToDto(result!);
        }
        public async Task<BookRequestDto> ApproveAsync(string id, ApproveRejectBookRequestDto dto, Guid librarianId)
        {
            var requestId = Guid.Parse(id);
            var request = await _bookRequestRepository.GetByIdAsync(requestId);
            if (request == null)
                throw new Exception("Request not found");
            if (request.Status != BookRequestStatus.Pending)
                throw new Exception("Only pending requests can be approved");
            var book = await _bookRepository.GetByIdAsync(request.BookId);
            if (book == null || book.AvailableCopies <= 0)
                throw new Exception("Book is no longer available");
            request.Status = BookRequestStatus.PendingPickup;
            request.ApprovalDate = DateTime.UtcNow;
            request.PickupDeadline = DateTime.UtcNow.AddDays(2);
            request.LibrarianNotes = dto.LibrarianNotes;
            request.ApprovedByLibrarianId = librarianId;
            var updatedRequest = await _bookRequestRepository.UpdateAsync(request);
            return MapToDto(updatedRequest);
        }
        public async Task<BookRequestDto> RejectAsync(string id, ApproveRejectBookRequestDto dto, Guid librarianId)
        {
            var requestId = Guid.Parse(id);
            var request = await _bookRequestRepository.GetByIdAsync(requestId);
            if (request == null)
                throw new Exception("Request not found");
            if (request.Status != BookRequestStatus.Pending)
                throw new Exception("Only pending requests can be rejected");
            request.Status = BookRequestStatus.Rejected;
            request.LibrarianNotes = dto.LibrarianNotes;
            request.ApprovedByLibrarianId = librarianId;
            var book = await _bookRepository.GetByIdAsync(request.BookId);
            if (book != null)
            {
                book.AvailableCopies += 1;
                await _bookRepository.UpdateAsync(book);
            }
            var updatedRequest = await _bookRequestRepository.UpdateAsync(request);
            return MapToDto(updatedRequest);
        }
        public async Task<BookRequestDto> CompletePickupAsync(string id, Guid librarianId)
        {
            try
            {
                var requestId = Guid.Parse(id);
                var request = await _bookRequestRepository.GetByIdAsync(requestId);
                if (request == null)
                    throw new Exception("Request not found");
                if (request.Status != BookRequestStatus.PendingPickup)
                    throw new Exception($"Request status is {request.Status}, expected PendingPickup");
                var book = await _bookRepository.GetByIdAsync(request.BookId);
                if (book == null)
                    throw new Exception("Book not found");
                var availableBookCopy = await _bookRequestRepository.GetAvailableBookCopyAsync(request.BookId);
                if (availableBookCopy == null)
                {
                    availableBookCopy = await _bookRequestRepository.CreateBookCopyAsync(request.BookId, request.TenantId);
                }
                var issueDto = new DTOs.BookIssue.CreateBookIssueDto
                {
                    UserId = request.UserId,
                    BookCopyId = availableBookCopy.Id,
                    DueDate = DateTime.UtcNow.AddDays(14)
                };
                var bookIssue = await _bookIssueService.CreateAsync(issueDto, request.TenantId, "Online");
                request.Status = BookRequestStatus.Issued;
                request.PickupDate = DateTime.UtcNow;
                request.BookIssueId = bookIssue.Id;
                var updatedRequest = await _bookRequestRepository.UpdateAsync(request);
                return MapToDto(updatedRequest);
            }
            catch (Exception ex)
            {
                throw new Exception($"Pickup failed: {ex.Message}");
            }
        }
        public async Task<bool> CancelAsync(Guid id, Guid userId)
        {
            var request = await _bookRequestRepository.GetByIdAsync(id);
            if (request == null)
                return false;
            if (request.UserId != userId)
                throw new Exception("You can only cancel your own requests");
            if (request.Status != BookRequestStatus.Pending && request.Status != BookRequestStatus.PendingPickup)
                throw new Exception("Only pending requests can be cancelled");
            var book = await _bookRepository.GetByIdAsync(request.BookId);
            if (book != null)
            {
                book.AvailableCopies += 1;
                await _bookRepository.UpdateAsync(book);
            }
            return await _bookRequestRepository.DeleteAsync(id);
        }
        public async Task ProcessExpiredRequestsAsync(Guid tenantId)
        {
            var expiredRequests = await _bookRequestRepository.GetExpiredRequestsAsync(tenantId);
            foreach (var request in expiredRequests)
            {
                request.Status = BookRequestStatus.Expired;
                await _bookRequestRepository.UpdateAsync(request);
            }
        }
        private BookRequestDto MapToDto(BookRequest request)
        {
            return new BookRequestDto
            {
                Id = request.Id.ToString(),
                BookTitle = request.Book?.Title ?? "",
                BookAuthor = request.Book?.Author ?? "",
                StudentName = request.User?.Name ?? "",
                StudentEmail = request.User?.Email ?? "",
                RequestDate = request.RequestDate,
                ApprovalDate = request.ApprovalDate,
                PickupDeadline = request.PickupDeadline,
                PickupDate = request.PickupDate,
                Status = request.Status,
                LibrarianNotes = request.LibrarianNotes,
                ApprovedByLibrarianName = request.ApprovedByLibrarian?.Name,
                BookAvailable = request.Book?.AvailableCopies > 0
            };
        }
    }
}
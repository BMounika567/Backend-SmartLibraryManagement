using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LibrarianDataController : BaseController
    {
        private readonly ContextClass _context;
        public LibrarianDataController(ContextClass context)
        {
            _context = context;
        }
        [HttpPost("get-dashboard-data")]
        public async Task<IActionResult> GetDashboardData([FromBody] DashboardActionRequest? request = null)
        {
            try
            {
                var tenantId = await GetTenantIdAsync(_context);
                if (request?.Action != null)
                {
                    var actionResult = await HandleAction(request, tenantId);
                    if (actionResult != null) return actionResult;
                }
                if (tenantId == Guid.Empty)
                {
                    return BadRequest(new { success = false, message = "Invalid tenant ID" });
                }
                var books = await _context.Books
                    .Where(b => b.TenantId == tenantId && b.IsActive)
                    .Include(b => b.Category)
                    .Select(b => new {
                        b.Id,
                        b.Title,
                        b.Author,
                        b.ISBN,
                        b.CategoryId,
                        CategoryName = b.Category.Name,
                        TotalCopies = _context.BookCopies.Count(bc => bc.BookId == b.Id),
                        AvailableCopies = _context.BookCopies.Count(bc => bc.BookId == b.Id && bc.Status == BookCopyStatus.Available),
                        b.CoverImageUrl
                    })
                    .ToListAsync();
                var categories = await _context.BookCategories
                    .Where(c => c.TenantId == tenantId)
                    .Select(c => new { c.Id, c.Name })
                    .ToListAsync();
                var members = await _context.Users
                    .Where(u => u.TenantId == tenantId)
                    .Select(u => new { u.Id, u.Name, u.Email, u.CreatedDate })
                    .ToListAsync();
                var bookRequests = await _context.BookRequests
                    .Where(r => r.TenantId == tenantId)
                    .Include(r => r.Book)
                    .Include(r => r.User)
                    .Select(r => new {
                        Id = r.Id.ToString(),
                        BookId = r.BookId.ToString(),
                        UserId = r.UserId.ToString(),
                        BookTitle = r.Book.Title,
                        BookAuthor = r.Book.Author,
                        StudentName = r.User.Name,
                        StudentEmail = r.User.Email,
                        r.RequestDate,
                        r.ApprovalDate,
                        r.PickupDeadline,
                        r.Status,
                        r.LibrarianNotes,
                        BookAvailable = r.Book.AvailableCopies > 0
                    })
                    .ToListAsync();
                var activeBookIssues = await _context.BookIssues
                    .Where(i => i.TenantId == tenantId && !i.IsReturned)
                    .Include(i => i.BookCopy)
                    .ThenInclude(bc => bc.Book)
                    .Include(i => i.User)
                    .Select(i => new {
                        Id = i.Id.ToString(),
                        BookTitle = i.BookCopy.Book.Title,
                        BookAuthor = i.BookCopy.Book.Author,
                        StudentName = i.User.Name,
                        UserEmail = i.User.Email,
                        CopyNumber = i.BookCopy.CopyNumber,
                        Barcode = i.BookCopy.Barcode,
                        i.IssueDate,
                        i.DueDate,
                        i.FineAmount,
                        i.IssueType,
                        IsOverdue = i.DueDate < DateTime.UtcNow
                    })
                    .ToListAsync();
                var overdueBookIssues = activeBookIssues.Where(i => i.IsOverdue).ToList();
                var bookReservations = await _context.BookReservations
                    .Where(r => r.TenantId == tenantId)
                    .Include(r => r.Book)
                    .Include(r => r.User)
                    .Select(r => new {
                        Id = r.Id.ToString(),
                        r.UserId,
                        UserName = r.User.Name,
                        UserEmail = r.User.Email,
                        r.BookId,
                        BookTitle = r.Book.Title,
                        BookAuthor = r.Book.Author,
                        BookISBN = r.Book.ISBN,
                        r.ReservedDate,
                        r.NotifiedDate,
                        r.PickupDeadline,
                        r.Priority,
                        r.Status,
                        r.CreatedDate
                    })
                    .ToListAsync();
                var finePayments = await _context.FinePayments
                    .Where(p => p.TenantId == tenantId)
                    .Include(p => p.User)
                    .Include(p => p.BookIssue)
                    .Select(p => new {
                        Id = p.Id.ToString(),
                        FineId = p.BookIssueId.ToString(),
                        UserId = p.UserId.ToString(),
                        MemberName = p.User.Name,
                        UserName = p.User.Name,
                        p.Amount,
                        p.PaymentDate,
                        p.PaymentMethod,
                        p.Status,
                        ReceiptNumber = p.ReceiptId ?? "",
                        TransactionId = p.TransactionId ?? "",
                        Notes = p.Notes ?? "",
                        ProcessedBy = p.Librarian != null ? p.Librarian.Name : ""
                    })
                    .ToListAsync();
                var librarySettings = await _context.LibrarySettings
                    .Where(ls => ls.TenantId == tenantId)
                    .FirstOrDefaultAsync();
                var currentUserId = GetUserId();
                var currentUser = await _context.Users
                    .Where(u => u.Id == currentUserId && u.TenantId == tenantId)
                    .Select(u => new {
                        Id = u.Id.ToString(),
                        Name = u.Name,
                        Email = u.Email,
                        PhoneNumber = u.PhoneNumber,
                        Role = u.Role,
                        LibraryMembershipId = u.LibraryMembershipId,
                        StudentId = u.StudentId,
                        ProfileImageUrl = u.ProfileImageUrl,
                        CreatedDate = u.CreatedDate
                    })
                    .FirstOrDefaultAsync();
                var fines = await _context.BookIssues
                    .Where(bi => bi.TenantId == tenantId && bi.FineAmount > 0)
                    .Include(bi => bi.User)
                    .Include(bi => bi.BookCopy)
                    .ThenInclude(bc => bc.Book)
                    .Include(bi => bi.FinePayments)
                    .Select(bi => new {
                        Id = bi.Id.ToString(),
                        UserId = bi.User.Id.ToString(),
                        BookIssueId = bi.Id.ToString(),
                        MemberName = bi.User.Name,
                        UserName = bi.User.Name,
                        MemberEmail = bi.User.Email,
                        UserEmail = bi.User.Email,
                        BookTitle = bi.BookCopy.Book.Title,
                        BookAuthor = bi.BookCopy.Book.Author,
                        BookId = bi.BookCopy.Book.Id.ToString(),
                        FineAmount = bi.FineAmount,
                        PaidAmount = bi.FinePayments.Sum(fp => fp.Amount),
                        PendingAmount = bi.FineAmount - bi.FinePayments.Sum(fp => fp.Amount),
                        Status = bi.FinePayments.Sum(fp => fp.Amount) >= bi.FineAmount ? "paid" : 
                                bi.FinePayments.Sum(fp => fp.Amount) > 0 ? "partial" : "pending",
                        IssueDate = bi.IssueDate,
                        DueDate = bi.DueDate,
                        ReturnDate = bi.ReturnDate,
                        IsReturned = bi.IsReturned,
                        DaysOverdue = bi.DueDate < DateTime.UtcNow && !bi.IsReturned ? (int)(DateTime.UtcNow - bi.DueDate).TotalDays : 0,
                        CreatedDate = bi.CreatedDate,
                        Payments = bi.FinePayments.Select(fp => new {
                            Id = fp.Id.ToString(),
                            Amount = fp.Amount,
                            PaymentDate = fp.PaymentDate,
                            PaymentMethod = fp.PaymentMethod,
                            Status = fp.Status
                        }).ToList()
                    })
                    .ToListAsync();
                var statistics = new {
                    TotalBooks = books.Count,
                    TotalMembers = members.Count,
                    ActiveIssues = activeBookIssues.Count,
                    OverdueBooks = overdueBookIssues.Count,
                    PendingRequests = bookRequests.Count(r => r.Status == BookRequestStatus.Pending),
                    ActiveReservations = bookReservations.Count(r => r.Status == "Active"),
                    TotalFines = activeBookIssues.Sum(i => i.FineAmount),
                    FinesCollectedToday = finePayments.Where(p => p.PaymentDate?.Date == DateTime.UtcNow.Date).Sum(p => p.Amount)
                };
                var result = new
                {
                    Books = books,
                    Categories = categories,
                    Members = members,
                    BookRequests = bookRequests,
                    ActiveBookIssues = activeBookIssues,
                    OverdueBookIssues = overdueBookIssues,
                    BookReservations = bookReservations,
                    FinePayments = finePayments,
                    Fines = fines,
                    LibrarySettings = librarySettings,
                    CurrentUser = currentUser,
                    Statistics = statistics
                };
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        private async Task<IActionResult?> HandleAction(DashboardActionRequest request, Guid tenantId)
        {
            try
            {
                switch (request.Action?.ToLower())
                {
                    case "addbook":
                        await AddBook(request.BookData, tenantId);
                        return null;
                    case "addbookcopies":
                        if (request.BookId.HasValue && request.NumberOfCopies.HasValue)
                        {
                            await CreateMultipleBookCopies(request.BookId.Value, request.NumberOfCopies.Value, tenantId);
                            return null;
                        }
                        break;
                    case "add-book-copies":
                        if (request.BookId.HasValue && request.NumberOfCopies.HasValue)
                        {
                            await CreateMultipleBookCopies(request.BookId.Value, request.NumberOfCopies.Value, tenantId);
                            return Ok(new { success = true, message = $"{request.NumberOfCopies} book copies created successfully" });
                        }
                        break;
                    case "update-book":
                        if (request.BookId.HasValue)
                        {
                            await UpdateBook(request.BookId.Value, request.BookData, tenantId);
                            return Ok(new { success = true, message = "Book updated successfully" });
                        }
                        break;
                    case "get-book-copies":
                        if (request.BookId.HasValue)
                        {
                            var copies = await GetBookCopies(request.BookId.Value, tenantId);
                            return Ok(new { success = true, data = copies });
                        }
                        break;
                    case "fix-book-counts":
                        if (request.BookId.HasValue)
                        {
                            await FixBookCounts(request.BookId.Value, tenantId);
                            return Ok(new { success = true, message = "Book counts fixed successfully" });
                        }
                        break;
                    case "get-book-copy-by-barcode":
                        if (!string.IsNullOrEmpty(request.Barcode))
                        {
                            var bookCopy = await GetBookCopyByBarcode(request.Barcode, tenantId);
                            if (bookCopy != null)
                            {
                                return Ok(new { success = true, data = bookCopy });
                            }
                            return NotFound(new { success = false, message = "Book copy not found" });
                        }
                        break;
                    case "get-return-requests":
                        var returnRequests = await GetReturnRequests(tenantId);
                        return Ok(new { success = true, data = returnRequests });
                        break;
                    case "get-all-fines":
                        var allFines = await GetAllFines(tenantId);
                        return Ok(new { success = true, data = allFines });
                        break;
                    case "get-overdue-fines":
                        var overdueFines = await GetOverdueFines(tenantId);
                        return Ok(new { success = true, data = overdueFines });
                        break;
                    case "get-user-fines":
                        if (request.UserId.HasValue)
                        {
                            var userFines = await GetUserFines(request.UserId.Value, tenantId);
                            return Ok(new { success = true, data = userFines });
                        }
                        break;
                    case "get-books-by-category":
                        if (request.CategoryId.HasValue)
                        {
                            var categoryBooks = await GetBooksByCategory(request.CategoryId.Value, tenantId);
                            return Ok(new { success = true, data = categoryBooks });
                        }
                        break;
                    case "check-category-constraints":
                        if (request.CategoryId.HasValue)
                        {
                            var constraints = await CheckCategoryConstraints(request.CategoryId.Value, tenantId);
                            return Ok(new { success = true, data = constraints });
                        }
                        break;
                    case "add-category":
                        await AddCategory(request.CategoryData, tenantId);
                        return null;
                    case "update-category":
                        if (request.CategoryId.HasValue)
                        {
                            await UpdateCategory(request.CategoryId.Value, request.CategoryData, tenantId);
                            return null;
                        }
                        break;
                    case "delete-category":
                        if (request.CategoryId.HasValue)
                        {
                            await DeleteCategory(request.CategoryId.Value, tenantId);
                            return null;
                        }
                        break;
                }
                return BadRequest(new { success = false, message = "Invalid action or missing parameters" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        private async Task CreateMultipleBookCopies(Guid bookId, int numberOfCopies, Guid tenantId)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == bookId && b.TenantId == tenantId);
            if (book == null) throw new Exception("Book not found");
            var existingCopiesCount = await _context.BookCopies.CountAsync(bc => bc.BookId == bookId);
            for (int i = 1; i <= numberOfCopies; i++)
            {
                var copyNumber = existingCopiesCount + i;
                var barcode = $"BC{bookId.ToString("N")[..8].ToUpper()}{copyNumber:D3}";
                var bookCopy = new BookCopy
                {
                    Id = Guid.NewGuid(),
                    BookId = bookId,
                    CopyNumber = copyNumber,
                    Barcode = barcode,
                    QRCode = barcode,
                    Status = BookCopyStatus.Available,
                    Condition = "Good",
                    CreatedDate = DateTime.UtcNow,
                    TenantId = tenantId
                };
                _context.BookCopies.Add(bookCopy);
            }
            await _context.SaveChangesAsync();
            var totalCopies = await _context.BookCopies.CountAsync(bc => bc.BookId == bookId);
            var availableCopies = await _context.BookCopies.CountAsync(bc => bc.BookId == bookId && bc.Status == BookCopyStatus.Available);
            book.TotalCopies = totalCopies;
            book.AvailableCopies = availableCopies;
            book.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
        private async Task UpdateBook(Guid bookId, dynamic bookData, Guid tenantId)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == bookId && b.TenantId == tenantId);
            if (book == null) throw new Exception("Book not found");
            var jsonElement = (System.Text.Json.JsonElement)bookData;
            if (jsonElement.TryGetProperty("Title", out var title)) book.Title = title.GetString() ?? book.Title;
            if (jsonElement.TryGetProperty("Author", out var author)) book.Author = author.GetString() ?? book.Author;
            if (jsonElement.TryGetProperty("ISBN", out var isbn)) book.ISBN = isbn.GetString() ?? book.ISBN;
            if (jsonElement.TryGetProperty("CategoryId", out var categoryId)) book.CategoryId = Guid.Parse(categoryId.GetString());
            book.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
        private async Task<object> GetBookCopies(Guid bookId, Guid tenantId)
        {
            return await _context.BookCopies
                .Where(bc => bc.BookId == bookId && bc.TenantId == tenantId)
                .Select(bc => new {
                    bc.Id,
                    bc.CopyNumber,
                    bc.Barcode,
                    bc.QRCode,
                    bc.Status,
                    bc.Condition
                })
                .ToListAsync();
        }
        private async Task AddBook(dynamic bookData, Guid tenantId)
        {
            var jsonElement = (System.Text.Json.JsonElement)bookData;
            var book = new Book
            {
                Id = Guid.NewGuid(),
                Title = jsonElement.TryGetProperty("title", out var title) ? title.GetString() ?? "" : "",
                Author = jsonElement.TryGetProperty("author", out var author) ? author.GetString() ?? "" : "",
                ISBN = jsonElement.TryGetProperty("isbn", out var isbn) ? isbn.GetString() ?? "" : "",
                CategoryId = jsonElement.TryGetProperty("categoryId", out var categoryId) ? Guid.Parse(categoryId.GetString()) : Guid.Empty,
                Description = jsonElement.TryGetProperty("description", out var description) ? description.GetString() ?? "" : "",
                PublishYear = jsonElement.TryGetProperty("publishYear", out var publishYear) ? publishYear.GetInt32() : DateTime.Now.Year,
                ShelfNumber = jsonElement.TryGetProperty("shelfNumber", out var shelfNumber) ? shelfNumber.GetString() ?? "" : "",
                Section = jsonElement.TryGetProperty("section", out var section) ? section.GetString() ?? "" : "",
                CoverImageUrl = jsonElement.TryGetProperty("coverImageUrl", out var coverImageUrl) ? coverImageUrl.GetString() ?? "" : "",
                Floor = jsonElement.TryGetProperty("floor", out var floor) ? floor.GetString() ?? "" : "",
                Aisle = jsonElement.TryGetProperty("aisle", out var aisle) ? aisle.GetString() ?? "" : "",
                LocationNotes = jsonElement.TryGetProperty("locationNotes", out var locationNotes) ? locationNotes.GetString() ?? "" : "",
                Publisher = jsonElement.TryGetProperty("publisher", out var publisher) ? publisher.GetString() ?? "" : "",
                Edition = jsonElement.TryGetProperty("edition", out var edition) ? edition.GetString() ?? "" : "",
                Language = jsonElement.TryGetProperty("language", out var language) ? language.GetString() ?? "English" : "English",
                PageCount = jsonElement.TryGetProperty("pageCount", out var pageCount) && pageCount.ValueKind != System.Text.Json.JsonValueKind.Null ? pageCount.GetInt32() : null,
                TotalCopies = jsonElement.TryGetProperty("totalCopies", out var totalCopies) ? totalCopies.GetInt32() : 1,
                AvailableCopies = jsonElement.TryGetProperty("totalCopies", out var availableCopies) ? availableCopies.GetInt32() : 1,
                CreatedDate = DateTime.UtcNow,
                TenantId = tenantId
            };
            _context.Books.Add(book);
            int copiesToCreate = book.TotalCopies;
            for (int i = 1; i <= copiesToCreate; i++)
            {
                var barcode = $"BC{book.Id.ToString("N")[..8].ToUpper()}{i:D3}";
                var bookCopy = new BookCopy
                {
                    Id = Guid.NewGuid(),
                    BookId = book.Id,
                    CopyNumber = i,
                    Barcode = barcode,
                    QRCode = barcode,
                    Status = BookCopyStatus.Available,
                    Condition = "Good",
                    CreatedDate = DateTime.UtcNow,
                    TenantId = tenantId
                };
                _context.BookCopies.Add(bookCopy);
            }
            await _context.SaveChangesAsync();
        }
        private async Task FixBookCounts(Guid bookId, Guid tenantId)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == bookId && b.TenantId == tenantId);
            if (book == null) throw new Exception("Book not found");
            var totalCopies = await _context.BookCopies.CountAsync(bc => bc.BookId == bookId);
            var availableCopies = await _context.BookCopies.CountAsync(bc => bc.BookId == bookId && bc.Status == BookCopyStatus.Available);
            book.TotalCopies = totalCopies;
            book.AvailableCopies = availableCopies;
            book.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
        private async Task<object?> GetBookCopyByBarcode(string barcode, Guid tenantId)
        {
            return await _context.BookCopies
                .Where(bc => (bc.Barcode == barcode || bc.QRCode == barcode) && bc.TenantId == tenantId)
                .Include(bc => bc.Book)
                .Select(bc => new {
                    bc.Id,
                    bc.Barcode,
                    bc.QRCode,
                    bc.CopyNumber,
                    bc.Status,
                    BookTitle = bc.Book.Title,
                    BookAuthor = bc.Book.Author,
                    BookId = bc.Book.Id
                })
                .FirstOrDefaultAsync();
        }
        private async Task<object> GetReturnRequests(Guid tenantId)
        {
            return await _context.BookIssues
                .Where(bi => bi.TenantId == tenantId && !bi.IsReturned)
                .Include(bi => bi.User)
                .Include(bi => bi.BookCopy)
                .ThenInclude(bc => bc.Book)
                .Select(bi => new {
                    Id = bi.Id.ToString(),
                    UserId = bi.User.Id,
                    UserName = bi.User.Name,
                    UserEmail = bi.User.Email,
                    BookTitle = bi.BookCopy.Book.Title,
                    BookAuthor = bi.BookCopy.Book.Author,
                    IssueDate = bi.IssueDate,
                    DueDate = bi.DueDate,
                    IsOverdue = bi.DueDate < DateTime.UtcNow,
                    Status = "Active"
                })
                .ToListAsync();
        }
        private async Task<object> GetAllFines(Guid tenantId)
        {
            return await _context.BookIssues
                .Where(bi => bi.TenantId == tenantId && bi.FineAmount > 0)
                .Include(bi => bi.User)
                .Include(bi => bi.BookCopy)
                .ThenInclude(bc => bc.Book)
                .Include(bi => bi.FinePayments)
                .Select(bi => new {
                    Id = bi.Id.ToString(),
                    UserId = bi.User.Id.ToString(),
                    UserName = bi.User.Name,
                    UserEmail = bi.User.Email,
                    BookTitle = bi.BookCopy.Book.Title,
                    BookAuthor = bi.BookCopy.Book.Author,
                    FineAmount = bi.FineAmount,
                    PaidAmount = bi.FinePayments.Sum(fp => fp.Amount),
                    PendingAmount = bi.FineAmount - bi.FinePayments.Sum(fp => fp.Amount),
                    Status = bi.FinePayments.Sum(fp => fp.Amount) >= bi.FineAmount ? "paid" : 
                            bi.FinePayments.Sum(fp => fp.Amount) > 0 ? "partial" : "pending",
                    DueDate = bi.DueDate,
                    IssueDate = bi.IssueDate,
                    ReturnDate = bi.ReturnDate,
                    IsReturned = bi.IsReturned,
                    Payments = bi.FinePayments.Select(fp => new {
                        Id = fp.Id.ToString(),
                        Amount = fp.Amount,
                        PaymentDate = fp.PaymentDate,
                        PaymentMethod = fp.PaymentMethod,
                        Status = fp.Status
                    }).ToList()
                })
                .OrderByDescending(f => f.DueDate)
                .ToListAsync();
        }
        private async Task<object> GetOverdueFines(Guid tenantId)
        {
            return await _context.BookIssues
                .Where(bi => bi.TenantId == tenantId && bi.DueDate < DateTime.UtcNow && !bi.IsReturned)
                .Include(bi => bi.User)
                .Include(bi => bi.BookCopy)
                .ThenInclude(bc => bc.Book)
                .Include(bi => bi.FinePayments)
                .Select(bi => new {
                    Id = bi.Id.ToString(),
                    UserId = bi.User.Id.ToString(),
                    UserName = bi.User.Name,
                    UserEmail = bi.User.Email,
                    BookTitle = bi.BookCopy.Book.Title,
                    BookAuthor = bi.BookCopy.Book.Author,
                    FineAmount = bi.FineAmount,
                    PaidAmount = bi.FinePayments.Sum(fp => fp.Amount),
                    PendingAmount = bi.FineAmount - bi.FinePayments.Sum(fp => fp.Amount),
                    Status = bi.FinePayments.Sum(fp => fp.Amount) >= bi.FineAmount ? "paid" : 
                            bi.FinePayments.Sum(fp => fp.Amount) > 0 ? "partial" : "pending",
                    DueDate = bi.DueDate,
                    IssueDate = bi.IssueDate,
                    ReturnDate = bi.ReturnDate,
                    IsReturned = bi.IsReturned,
                    Payments = bi.FinePayments.Select(fp => new {
                        Id = fp.Id.ToString(),
                        Amount = fp.Amount,
                        PaymentDate = fp.PaymentDate,
                        PaymentMethod = fp.PaymentMethod,
                        Status = fp.Status
                    }).ToList()
                })
                .OrderBy(f => f.DueDate)
                .ToListAsync();
        }
        private async Task<object> GetUserFines(Guid userId, Guid tenantId)
        {
            return await _context.BookIssues
                .Where(bi => bi.UserId == userId && bi.TenantId == tenantId && bi.FineAmount > 0)
                .Include(bi => bi.User)
                .Include(bi => bi.BookCopy)
                .ThenInclude(bc => bc.Book)
                .Include(bi => bi.FinePayments)
                .Select(bi => new {
                    Id = bi.Id.ToString(),
                    UserId = bi.User.Id.ToString(),
                    UserName = bi.User.Name,
                    UserEmail = bi.User.Email,
                    BookTitle = bi.BookCopy.Book.Title,
                    BookAuthor = bi.BookCopy.Book.Author,
                    FineAmount = bi.FineAmount,
                    PaidAmount = bi.FinePayments.Sum(fp => fp.Amount),
                    PendingAmount = bi.FineAmount - bi.FinePayments.Sum(fp => fp.Amount),
                    Status = bi.FinePayments.Sum(fp => fp.Amount) >= bi.FineAmount ? "paid" : 
                            bi.FinePayments.Sum(fp => fp.Amount) > 0 ? "partial" : "pending",
                    DueDate = bi.DueDate,
                    IssueDate = bi.IssueDate,
                    ReturnDate = bi.ReturnDate,
                    IsReturned = bi.IsReturned,
                    Payments = bi.FinePayments.Select(fp => new {
                        Id = fp.Id.ToString(),
                        Amount = fp.Amount,
                        PaymentDate = fp.PaymentDate,
                        PaymentMethod = fp.PaymentMethod,
                        Status = fp.Status
                    }).ToList()
                })
                .OrderByDescending(f => f.DueDate)
                .ToListAsync();
        }
        private async Task<object> GetBooksByCategory(Guid categoryId, Guid tenantId)
        {
            return await _context.Books
                .Where(b => b.CategoryId == categoryId && b.TenantId == tenantId)
                .Select(b => new {
                    b.Id,
                    b.Title,
                    b.Author,
                    b.ISBN,
                    b.CategoryId,
                    b.TotalCopies,
                    b.AvailableCopies,
                    b.CoverImageUrl
                })
                .ToListAsync();
        }
        private async Task<object> CheckCategoryConstraints(Guid categoryId, Guid tenantId)
        {
            var books = await _context.Books
                .Where(b => b.CategoryId == categoryId && b.TenantId == tenantId)
                .ToListAsync();
            var bookIds = books.Select(b => b.Id).ToList();
            var bookCopies = await _context.BookCopies
                .Where(bc => bookIds.Contains(bc.BookId))
                .ToListAsync();
            var bookIssues = await _context.BookIssues
                .Where(bi => bookIds.Contains(bi.BookCopy.BookId))
                .ToListAsync();
            var bookReservations = await _context.BookReservations
                .Where(br => bookIds.Contains(br.BookId))
                .ToListAsync();
            var bookRequests = await _context.BookRequests
                .Where(br => bookIds.Contains(br.BookId))
                .ToListAsync();
            return new {
                CategoryId = categoryId,
                BooksCount = books.Count,
                BookCopiesCount = bookCopies.Count,
                BookIssuesCount = bookIssues.Count,
                BookReservationsCount = bookReservations.Count,
                BookRequestsCount = bookRequests.Count,
                Books = books.Select(b => new { b.Id, b.Title }).ToList(),
                CanDelete = books.Count == 0 && bookCopies.Count == 0 && bookIssues.Count == 0 && bookReservations.Count == 0 && bookRequests.Count == 0
            };
        }
        private async Task<BookCategory> AddCategory(dynamic? categoryData, Guid tenantId)
        {
            var jsonElement = (System.Text.Json.JsonElement)categoryData;
            string categoryName = jsonElement.ValueKind != System.Text.Json.JsonValueKind.Null && jsonElement.TryGetProperty("name", out var name) 
                ? name.GetString() ?? "New Category" 
                : "New Category";
            var category = new BookCategory
            {
                Id = Guid.NewGuid(),
                Name = categoryName,
                CreatedDate = DateTime.UtcNow,
                TenantId = tenantId
            };
            _context.BookCategories.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }
        private async Task UpdateCategory(Guid categoryId, dynamic categoryData, Guid tenantId)
        {
            var category = await _context.BookCategories
                .FirstOrDefaultAsync(c => c.Id == categoryId && c.TenantId == tenantId);
            if (category == null) throw new Exception("Category not found");
            var jsonElement = (System.Text.Json.JsonElement)categoryData;
            if (jsonElement.ValueKind != System.Text.Json.JsonValueKind.Null && jsonElement.TryGetProperty("name", out var name))
            {
                category.Name = name.GetString() ?? category.Name;
            }
            category.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
        private async Task DeleteCategory(Guid categoryId, Guid tenantId)
        {
            var category = await _context.BookCategories
                .FirstOrDefaultAsync(c => c.Id == categoryId && c.TenantId == tenantId);
            if (category == null) throw new Exception("Category not found");
            var hasActiveBooks = await _context.Books
                .AnyAsync(b => b.CategoryId == categoryId && b.IsActive);
            if (hasActiveBooks)
            {
                throw new Exception("Cannot delete category. It contains active books.");
            }
            _context.BookCategories.Remove(category);
            await _context.SaveChangesAsync();
        }
    }
    public class DashboardActionRequest
    {
        public string? Action { get; set; }
        public Guid? BookId { get; set; }
        public int? NumberOfCopies { get; set; }
        public dynamic? BookData { get; set; }
        public string? Barcode { get; set; }
        public Guid? UserId { get; set; }
        public Guid? CategoryId { get; set; }
        public dynamic? CategoryData { get; set; }
    }
}
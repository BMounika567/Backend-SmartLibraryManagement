using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "SuperAdmin")]
    public class SuperAdminDashboardController : BaseController
    {
        private readonly IBookService _bookService;
        private readonly IBookIssueService _bookIssueService;
        private readonly IBookReservationService _bookReservationService;
        private readonly IFinePaymentService _finePaymentService;
        private readonly IUserService _userService;
        private readonly ILibraryService _libraryService;
        private readonly ILibraryRegistrationService _libraryRegistrationService;
        public SuperAdminDashboardController(
            IBookService bookService,
            IBookIssueService bookIssueService,
            IBookReservationService bookReservationService,
            IFinePaymentService finePaymentService,
            IUserService userService,
            ILibraryService libraryService,
            ILibraryRegistrationService libraryRegistrationService)
        {
            _bookService = bookService;
            _bookIssueService = bookIssueService;
            _bookReservationService = bookReservationService;
            _finePaymentService = finePaymentService;
            _userService = userService;
            _libraryService = libraryService;
            _libraryRegistrationService = libraryRegistrationService;
        }
        [HttpGet("statistics")]
        public async Task<IActionResult> GetGlobalStatistics()
        {
            try
            {
                var libraries = await _libraryService.GetAllAsync();
                var totalLibraries = libraries.Count();
                var activeLibraries = libraries.Count(l => l.IsActive);
                var allUsers = new List<dynamic>();
                var totalUsers = 0;
                var superAdmins = 0;
                var libraryAdmins = 0;
                var librarians = 0;
                var members = 0;
                foreach (var library in libraries)
                {
                    try
                    {
                        var libraryUsers = await _userService.GetUsersByLibraryAsync(library.Id);
                        totalUsers += libraryUsers.Count();
                        superAdmins += libraryUsers.Count(u => u.Role == "SuperAdmin");
                        libraryAdmins += libraryUsers.Count(u => u.Role == "LibraryAdmin");
                        librarians += libraryUsers.Count(u => u.Role == "Librarian");
                        members += libraryUsers.Count(u => u.Role == "Member");
                    }
                    catch
                    {
                    }
                }
                var totalBooks = 0;
                foreach (var library in libraries)
                {
                    try
                    {
                        var libraryBooks = await _bookService.GetAllAsync(library.Id);
                        totalBooks += libraryBooks.Count();
                    }
                    catch
                    {
                    }
                }
                var allFines = await _finePaymentService.GetAllAsync();
                var totalFines = allFines.Where(f => f.Status == "Paid").Sum(f => f.Amount);
                var mostActiveLibraries = libraries.Select(library => new
                {
                    Id = library.Id,
                    Name = library.Name,
                    TotalUsers = 0,
                    TotalBooks = 0,
                    ActivityScore = 100
                }).Take(5).ToList();
                var result = new
                {
                    TotalLibraries = totalLibraries,
                    ActiveLibraries = activeLibraries,
                    TotalUsers = totalUsers,
                    TotalBooks = totalBooks,
                    TotalFines = totalFines,
                    SuperAdmins = superAdmins,
                    LibraryAdmins = libraryAdmins,
                    Librarians = librarians,
                    Members = members,
                    MostActiveLibraries = mostActiveLibraries
                };
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var libraries = await _libraryService.GetAllAsync();
                var allUsers = new List<dynamic>();
                foreach (var library in libraries)
                {
                    try
                    {
                        var libraryUsers = await _userService.GetUsersByLibraryAsync(library.Id);
                        foreach (var user in libraryUsers)
                        {
                            allUsers.Add(new
                            {
                                Id = user.Id,
                                Name = user.Name,
                                Email = user.Email,
                                Role = user.Role,
                                LibraryId = library.Id,
                                LibraryName = library.Name,
                                CreatedDate = user.CreatedDate,
                                IsActive = true
                            });
                        }
                    }
                    catch
                    {
                    }
                }
                return Ok(new { success = true, data = allUsers });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("books")]
        public async Task<IActionResult> GetAllBooks()
        {
            try
            {
                var libraries = await _libraryService.GetAllAsync();
                var allBooks = new List<dynamic>();
                foreach (var library in libraries)
                {
                    try
                    {
                        var libraryBooks = await _bookService.GetAllAsync(library.Id);
                        foreach (var book in libraryBooks)
                        {
                            allBooks.Add(new
                            {
                                Id = book.Id,
                                Title = book.Title,
                                Author = book.Author,
                                ISBN = book.ISBN,
                                LibraryId = library.Id,
                                LibraryName = library.Name,
                                TotalCopies = book.TotalCopies,
                                AvailableCopies = book.AvailableCopies
                            });
                        }
                    }
                    catch
                    {
                    }
                }
                return Ok(new { success = true, data = allBooks });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("fines")]
        public async Task<IActionResult> GetSystemFines()
        {
            try
            {
                var allFines = await _finePaymentService.GetAllAsync();
                var finesSummary = allFines.Select(fine => new
                {
                    Id = fine.Id,
                    Amount = fine.Amount,
                    Status = fine.Status,
                    CreatedDate = fine.CreatedDate,
                    UserName = fine.UserName ?? "Unknown User",
                    BookTitle = fine.BookTitle ?? "Unknown Book"
                }).ToList();
                return Ok(new { success = true, data = finesSummary });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("support")]
        public async Task<IActionResult> GetSupportTickets()
        {
            try
            {
                var supportTickets = new List<dynamic>();
                return Ok(new { success = true, data = supportTickets });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-dashboard-data")]
        public async Task<IActionResult> GetDashboardData()
        {
            try
            {
                var libraries = await _libraryService.GetAllAsync();
                var allUsers = new List<dynamic>();
                var allBooks = new List<dynamic>();
                var totalUsers = 0;
                var totalBooks = 0;
                foreach (var library in libraries)
                {
                    try
                    {
                        var libraryUsers = await _userService.GetUsersByLibraryAsync(library.Id);
                        totalUsers += libraryUsers.Count();
                        foreach (var user in libraryUsers)
                        {
                            allUsers.Add(new
                            {
                                Id = user.Id,
                                Name = user.Name,
                                Email = user.Email,
                                Role = user.Role,
                                LibraryId = library.Id,
                                LibraryName = library.Name,
                                CreatedDate = user.CreatedDate,
                                IsApprovedByAdmin = user.IsApprovedByAdmin
                            });
                        }
                        var libraryBooks = await _bookService.GetAllAsync(library.Id);
                        totalBooks += libraryBooks.Count();
                        foreach (var book in libraryBooks)
                        {
                            allBooks.Add(new
                            {
                                Id = book.Id,
                                Title = book.Title,
                                Author = book.Author,
                                ISBN = book.ISBN,
                                LibraryId = library.Id,
                                LibraryName = library.Name,
                                TotalCopies = book.TotalCopies,
                                AvailableCopies = book.AvailableCopies,
                                IsAvailable = book.AvailableCopies > 0
                            });
                        }
                    }
                    catch { }
                }
                var allFines = await _finePaymentService.GetAllAsync();
                var systemFines = allFines.Select(fine => new
                {
                    Id = fine.Id,
                    Amount = fine.Amount,
                    Status = fine.Status,
                    CreatedDate = fine.CreatedDate,
                    UserName = fine.UserName ?? "Unknown User",
                    BookTitle = fine.BookTitle ?? "Unknown Book"
                }).ToList();
                var supportTickets = new List<dynamic>();
                var pendingRequests = await _libraryRegistrationService.GetPendingRequestsAsync();
                var allRequests = await _libraryRegistrationService.GetAllAsync();
                var statistics = new
                {
                    TotalLibraries = libraries.Count(),
                    ActiveLibraries = libraries.Count(l => l.IsActive),
                    TotalUsers = totalUsers,
                    TotalBooks = totalBooks,
                    TotalFines = allFines.Where(f => f.Status == "Paid").Sum(f => f.Amount),
                    SuperAdmins = allUsers.Count(u => u.Role == "SuperAdmin"),
                    LibraryAdmins = allUsers.Count(u => u.Role == "LibraryAdmin"),
                    Librarians = allUsers.Count(u => u.Role == "Librarian"),
                    Members = allUsers.Count(u => u.Role == "Member")
                };
                var result = new
                {
                    Statistics = statistics,
                    AllUsers = allUsers,
                    AllBooks = allBooks,
                    SystemFines = systemFines,
                    SupportTickets = supportTickets,
                    PendingRequests = pendingRequests,
                    AllRequests = allRequests
                };
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpPost("approve-library")]
        public async Task<IActionResult> ApproveLibrary([FromBody] ApproveLibraryRequest request)
        {
            try
            {
                var userId = GetUserId();
                var result = await _libraryRegistrationService.ApproveRequestAsync(Guid.Parse(request.RequestId), userId);
                return Ok(new { success = true, data = result, message = "Library registration approved successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpPost("reject-library")]
        public async Task<IActionResult> RejectLibrary([FromBody] RejectLibraryRequest request)
        {
            try
            {
                var userId = GetUserId();
                var result = await _libraryRegistrationService.RejectRequestAsync(Guid.Parse(request.RequestId), request.Reason, userId);
                return Ok(new { success = true, data = result, message = "Library registration rejected" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpGet("reports/monthly")]
        public async Task<IActionResult> GetMonthlySystemReport()
        {
            try
            {
                var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
                var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);
                var libraries = await _libraryService.GetAllAsync();
                var monthlyStats = new
                {
                    Month = DateTime.UtcNow.ToString("MMMM yyyy"),
                    NewLibraries = libraries.Count(l => l.CreatedDate >= startOfMonth && l.CreatedDate <= endOfMonth),
                    TotalRevenue = 0,
                    ActiveUsers = 0,
                    SystemUptime = "99.9%"
                };
                return Ok(new { success = true, data = monthlyStats });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
    public class ApproveLibraryRequest
    {
        public string RequestId { get; set; }
    }
    public class RejectLibraryRequest
    {
        public string RequestId { get; set; }
        public string Reason { get; set; }
    }
}
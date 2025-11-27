using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class ReportRepository : IReportRepository
    {
        private readonly ContextClass _context;
        public ReportRepository(ContextClass context)
        {
            _context = context;
        }
        public async Task<IEnumerable<PopularBookReportDto>> GetPopularBooksReportAsync(string tenantId, int limit = 10)
        {
            var tenantGuid = Guid.Parse(tenantId);
            return await _context.Books
                .Where(b => b.TenantId == tenantGuid)
                .Select(b => new PopularBookReportDto
                {
                    BookId = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    ISBN = b.ISBN,
                    Category = b.Category != null ? b.Category.Name : "Uncategorized",
                    TotalIssues = b.IssueCount,
                    CurrentlyIssued = b.TotalCopies - b.AvailableCopies,
                    AvailableCopies = b.AvailableCopies,
                    AverageRating = b.Reviews.Any() ? Math.Round(b.Reviews.Average(r => r.Rating), 2) : 0,
                    TotalReviews = b.Reviews.Count,
                    LastIssued = b.LastIssuedDate
                })
                .OrderByDescending(b => b.TotalIssues)
                .Take(limit)
                .ToListAsync();
        }
        public async Task<IEnumerable<ActiveUserReportDto>> GetActiveUsersReportAsync(string tenantId, int limit = 10)
        {
            var tenantGuid = Guid.Parse(tenantId);
            return await _context.Users
                .Where(u => u.TenantId == tenantGuid)
                .Select(u => new ActiveUserReportDto
                {
                    UserId = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    MembershipId = u.LibraryMembershipId ?? "",
                    TotalBooksIssued = u.BookIssues.Count,
                    CurrentlyIssued = u.BookIssues.Count(bi => !bi.IsReturned),
                    OverdueBooks = u.BookIssues.Count(bi => !bi.IsReturned && bi.DueDate < DateTime.UtcNow),
                    TotalFines = u.FinePayments.Sum(fp => fp.Amount),
                    LastActivity = u.BookIssues.Any() ? u.BookIssues.Max(bi => bi.IssueDate) : u.CreatedDate,
                    JoinDate = u.CreatedDate
                })
                .OrderByDescending(u => u.TotalBooksIssued)
                .Take(limit)
                .ToListAsync();
        }
        public async Task<FinancialSummaryDto> GetFinancialSummaryAsync(string tenantId)
        {
            var tenantGuid = Guid.Parse(tenantId);
            var finePayments = await _context.FinePayments
                .Where(fp => fp.TenantId == tenantGuid)
                .ToListAsync();
            var overdueIssues = await _context.BookIssues
                .Where(bi => bi.TenantId == tenantGuid && !bi.IsReturned && bi.DueDate < DateTime.UtcNow)
                .ToListAsync();
            var monthlyTrends = finePayments
                .GroupBy(fp => new { fp.CreatedDate.Year, fp.CreatedDate.Month })
                .Select(g => new MonthlyRevenueDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    MonthName = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMMM yyyy"),
                    Revenue = g.Sum(fp => fp.Amount),
                    PaymentCount = g.Count()
                })
                .OrderBy(m => m.Year).ThenBy(m => m.Month)
                .ToList();
            return new FinancialSummaryDto
            {
                TotalFinesCollected = finePayments.Sum(fp => fp.Amount),
                OutstandingFines = overdueIssues.Sum(oi => oi.FineAmount),
                MonthlyRevenue = monthlyTrends.LastOrDefault()?.Revenue ?? 0,
                TotalPayments = finePayments.Count,
                OverdueCount = overdueIssues.Count,
                AverageFineAmount = finePayments.Any() ? Math.Round(finePayments.Average(fp => fp.Amount), 2) : 0,
                MonthlyTrends = monthlyTrends
            };
        }
        public async Task<IEnumerable<OverdueBookReportDto>> GetOverdueBooksReportAsync(string tenantId)
        {
            var tenantGuid = Guid.Parse(tenantId);
            var currentDate = DateTime.UtcNow;
            var overdueIssues = await _context.BookIssues
                .Where(bi => bi.TenantId == tenantGuid && !bi.IsReturned && bi.DueDate < currentDate)
                .Include(bi => bi.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Include(bi => bi.User)
                .ToListAsync();
            return overdueIssues.Select(bi => new OverdueBookReportDto
            {
                IssueId = bi.Id,
                BookTitle = bi.BookCopy.Book.Title,
                BookAuthor = bi.BookCopy.Book.Author,
                UserName = bi.User.Name,
                UserEmail = bi.User.Email,
                UserPhone = bi.User.PhoneNumber ?? "",
                Barcode = bi.BookCopy.Barcode,
                IssueDate = bi.IssueDate,
                DueDate = bi.DueDate,
                DaysOverdue = (int)(currentDate - bi.DueDate).TotalDays,
                FineAmount = bi.FineAmount
            })
            .OrderByDescending(o => o.DaysOverdue)
            .ToList();
        }
        public async Task<IEnumerable<CategoryTrendDto>> GetCategoryTrendsReportAsync(string tenantId)
        {
            var tenantGuid = Guid.Parse(tenantId);
            return await _context.BookCategories
                .Where(bc => bc.TenantId == tenantGuid)
                .Select(bc => new CategoryTrendDto
                {
                    CategoryName = bc.Name,
                    TotalBooks = bc.Books.Count,
                    TotalIssues = bc.Books.Sum(b => b.IssueCount),
                    CurrentlyIssued = bc.Books.Sum(b => b.TotalCopies - b.AvailableCopies),
                    AverageRating = bc.Books.SelectMany(b => b.Reviews).Any() ? 
                        Math.Round(bc.Books.SelectMany(b => b.Reviews).Average(r => r.Rating), 2) : 0,
                    TotalReviews = bc.Books.SelectMany(b => b.Reviews).Count()
                })
                .ToListAsync();
        }
        public async Task<LibraryDashboardDto> GetLibraryDashboardAsync(string tenantId)
        {
            var tenantGuid = Guid.Parse(tenantId);
            var today = DateTime.UtcNow.Date;
            var topBooks = await GetPopularBooksReportAsync(tenantId, 5);
            var categoryTrends = await GetCategoryTrendsReportAsync(tenantId);
            var dashboard = new LibraryDashboardDto
            {
                TotalBooks = await _context.Books.CountAsync(b => b.TenantId == tenantGuid),
                TotalCopies = await _context.Books.Where(b => b.TenantId == tenantGuid).SumAsync(b => b.TotalCopies),
                AvailableCopies = await _context.Books.Where(b => b.TenantId == tenantGuid).SumAsync(b => b.AvailableCopies),
                TotalUsers = await _context.Users.CountAsync(u => u.TenantId == tenantGuid),
                ActiveUsers = await _context.Users.CountAsync(u => u.TenantId == tenantGuid && u.BookIssues.Any(bi => !bi.IsReturned)),
                OverdueBooks = await _context.BookIssues.CountAsync(bi => bi.TenantId == tenantGuid && !bi.IsReturned && bi.DueDate < DateTime.UtcNow),
                PendingReservations = await _context.BookReservations.CountAsync(br => br.TenantId == tenantGuid && br.Status == "Pending"),
                TotalFinesCollected = await _context.FinePayments.Where(fp => fp.TenantId == tenantGuid).SumAsync(fp => fp.Amount),
                OutstandingFines = await _context.BookIssues.Where(bi => bi.TenantId == tenantGuid && !bi.IsReturned && bi.DueDate < DateTime.UtcNow).SumAsync(bi => bi.FineAmount),
                TodayIssues = await _context.BookIssues.CountAsync(bi => bi.TenantId == tenantGuid && bi.IssueDate.Date == today),
                TodayReturns = await _context.BookIssues.CountAsync(bi => bi.TenantId == tenantGuid && bi.ReturnDate.HasValue && bi.ReturnDate.Value.Date == today),
                TopBooks = topBooks.ToList(),
                CategoryTrends = categoryTrends.ToList()
            };
            dashboard.IssuedCopies = dashboard.TotalCopies - dashboard.AvailableCopies;
            return dashboard;
        }
    }
}
namespace SmartLibraryManagementSystem_Backend.DTOs
{
    public class PopularBookReportDto
    {
        public Guid BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int TotalIssues { get; set; }
        public int CurrentlyIssued { get; set; }
        public int AvailableCopies { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public DateTime? LastIssued { get; set; }
    }
    public class ActiveUserReportDto
    {
        public Guid UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string MembershipId { get; set; } = string.Empty;
        public int TotalBooksIssued { get; set; }
        public int CurrentlyIssued { get; set; }
        public int OverdueBooks { get; set; }
        public decimal TotalFines { get; set; }
        public DateTime LastActivity { get; set; }
        public DateTime JoinDate { get; set; }
    }
    public class FinancialSummaryDto
    {
        public decimal TotalFinesCollected { get; set; }
        public decimal OutstandingFines { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public int TotalPayments { get; set; }
        public int OverdueCount { get; set; }
        public decimal AverageFineAmount { get; set; }
        public List<MonthlyRevenueDto> MonthlyTrends { get; set; } = new();
    }
    public class MonthlyRevenueDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int PaymentCount { get; set; }
    }
    public class OverdueBookReportDto
    {
        public Guid IssueId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public string BookAuthor { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public int DaysOverdue { get; set; }
        public decimal FineAmount { get; set; }
        public string UserPhone { get; set; } = string.Empty;
    }
    public class CategoryTrendDto
    {
        public string CategoryName { get; set; } = string.Empty;
        public int TotalBooks { get; set; }
        public int TotalIssues { get; set; }
        public int CurrentlyIssued { get; set; }
        public double PopularityPercentage { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
    }
    public class LibraryDashboardDto
    {
        public int TotalBooks { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public int IssuedCopies { get; set; }
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int OverdueBooks { get; set; }
        public int PendingReservations { get; set; }
        public decimal TotalFinesCollected { get; set; }
        public decimal OutstandingFines { get; set; }
        public int TodayIssues { get; set; }
        public int TodayReturns { get; set; }
        public List<PopularBookReportDto> TopBooks { get; set; } = new();
        public List<CategoryTrendDto> CategoryTrends { get; set; } = new();
    }
}
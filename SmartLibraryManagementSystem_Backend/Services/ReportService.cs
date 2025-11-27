using ClosedXML.Excel;
using SmartLibraryManagementSystem_Backend.DTOs;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public interface IReportService
    {
        byte[] GeneratePopularBooksExcel(IEnumerable<PopularBookReportDto> data);
        byte[] GenerateActiveUsersExcel(IEnumerable<ActiveUserReportDto> data);
        byte[] GenerateFinancialSummaryExcel(FinancialSummaryDto data);
        byte[] GenerateOverdueBooksExcel(IEnumerable<OverdueBookReportDto> data);
    }
    public class ReportService : IReportService
    {
        public byte[] GeneratePopularBooksExcel(IEnumerable<PopularBookReportDto> data)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Popular Books Report");
            worksheet.Cell(1, 1).Value = "Rank";
            worksheet.Cell(1, 2).Value = "Title";
            worksheet.Cell(1, 3).Value = "Author";
            worksheet.Cell(1, 4).Value = "ISBN";
            worksheet.Cell(1, 5).Value = "Category";
            worksheet.Cell(1, 6).Value = "Total Issues";
            worksheet.Cell(1, 7).Value = "Currently Issued";
            worksheet.Cell(1, 8).Value = "Available Copies";
            worksheet.Cell(1, 9).Value = "Average Rating";
            worksheet.Cell(1, 10).Value = "Total Reviews";
            worksheet.Cell(1, 11).Value = "Last Issued";
            var headerRange = worksheet.Range(1, 1, 1, 11);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
            int row = 2;
            int rank = 1;
            foreach (var book in data)
            {
                worksheet.Cell(row, 1).Value = rank++;
                worksheet.Cell(row, 2).Value = book.Title;
                worksheet.Cell(row, 3).Value = book.Author;
                worksheet.Cell(row, 4).Value = book.ISBN;
                worksheet.Cell(row, 5).Value = book.Category;
                worksheet.Cell(row, 6).Value = book.TotalIssues;
                worksheet.Cell(row, 7).Value = book.CurrentlyIssued;
                worksheet.Cell(row, 8).Value = book.AvailableCopies;
                worksheet.Cell(row, 9).Value = book.AverageRating;
                worksheet.Cell(row, 10).Value = book.TotalReviews;
                worksheet.Cell(row, 11).Value = book.LastIssued?.ToString("yyyy-MM-dd") ?? "Never";
                row++;
            }
            worksheet.Columns().AdjustToContents();
            worksheet.Row(1).InsertRowsAbove(2);
            worksheet.Cell(1, 1).Value = $"Popular Books Report - Generated on {DateTime.Now:yyyy-MM-dd HH:mm}";
            worksheet.Cell(1, 1).Style.Font.Bold = true;
            worksheet.Cell(1, 1).Style.Font.FontSize = 14;
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
        public byte[] GenerateActiveUsersExcel(IEnumerable<ActiveUserReportDto> data)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Active Users Report");
            worksheet.Cell(1, 1).Value = "Rank";
            worksheet.Cell(1, 2).Value = "Name";
            worksheet.Cell(1, 3).Value = "Email";
            worksheet.Cell(1, 4).Value = "Membership ID";
            worksheet.Cell(1, 5).Value = "Total Books Issued";
            worksheet.Cell(1, 6).Value = "Currently Issued";
            worksheet.Cell(1, 7).Value = "Overdue Books";
            worksheet.Cell(1, 8).Value = "Total Fines";
            worksheet.Cell(1, 9).Value = "Last Activity";
            worksheet.Cell(1, 10).Value = "Join Date";
            var headerRange = worksheet.Range(1, 1, 1, 10);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightGreen;
            int row = 2;
            int rank = 1;
            foreach (var user in data)
            {
                worksheet.Cell(row, 1).Value = rank++;
                worksheet.Cell(row, 2).Value = user.Name;
                worksheet.Cell(row, 3).Value = user.Email;
                worksheet.Cell(row, 4).Value = user.MembershipId;
                worksheet.Cell(row, 5).Value = user.TotalBooksIssued;
                worksheet.Cell(row, 6).Value = user.CurrentlyIssued;
                worksheet.Cell(row, 7).Value = user.OverdueBooks;
                worksheet.Cell(row, 8).Value = user.TotalFines;
                worksheet.Cell(row, 9).Value = user.LastActivity.ToString("yyyy-MM-dd");
                worksheet.Cell(row, 10).Value = user.JoinDate.ToString("yyyy-MM-dd");
                row++;
            }
            worksheet.Columns().AdjustToContents();
            worksheet.Row(1).InsertRowsAbove(2);
            worksheet.Cell(1, 1).Value = $"Active Users Report - Generated on {DateTime.Now:yyyy-MM-dd HH:mm}";
            worksheet.Cell(1, 1).Style.Font.Bold = true;
            worksheet.Cell(1, 1).Style.Font.FontSize = 14;
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
        public byte[] GenerateFinancialSummaryExcel(FinancialSummaryDto data)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Financial Summary");
            worksheet.Cell(1, 1).Value = $"Financial Summary Report - Generated on {DateTime.Now:yyyy-MM-dd HH:mm}";
            worksheet.Cell(1, 1).Style.Font.Bold = true;
            worksheet.Cell(1, 1).Style.Font.FontSize = 14;
            worksheet.Cell(3, 1).Value = "Financial Overview";
            worksheet.Cell(3, 1).Style.Font.Bold = true;
            worksheet.Cell(3, 1).Style.Fill.BackgroundColor = XLColor.LightYellow;
            worksheet.Cell(4, 1).Value = "Total Fines Collected:";
            worksheet.Cell(4, 2).Value = data.TotalFinesCollected;
            worksheet.Cell(5, 1).Value = "Outstanding Fines:";
            worksheet.Cell(5, 2).Value = data.OutstandingFines;
            worksheet.Cell(6, 1).Value = "Monthly Revenue:";
            worksheet.Cell(6, 2).Value = data.MonthlyRevenue;
            worksheet.Cell(7, 1).Value = "Total Payments:";
            worksheet.Cell(7, 2).Value = data.TotalPayments;
            worksheet.Cell(8, 1).Value = "Overdue Count:";
            worksheet.Cell(8, 2).Value = data.OverdueCount;
            worksheet.Cell(9, 1).Value = "Average Fine Amount:";
            worksheet.Cell(9, 2).Value = data.AverageFineAmount;
            if (data.MonthlyTrends.Any())
            {
                worksheet.Cell(11, 1).Value = "Monthly Revenue Trends";
                worksheet.Cell(11, 1).Style.Font.Bold = true;
                worksheet.Cell(11, 1).Style.Fill.BackgroundColor = XLColor.LightYellow;
                worksheet.Cell(12, 1).Value = "Month";
                worksheet.Cell(12, 2).Value = "Revenue";
                worksheet.Cell(12, 3).Value = "Payment Count";
                var headerRange = worksheet.Range(12, 1, 12, 3);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
                int row = 13;
                foreach (var trend in data.MonthlyTrends)
                {
                    worksheet.Cell(row, 1).Value = trend.MonthName;
                    worksheet.Cell(row, 2).Value = trend.Revenue;
                    worksheet.Cell(row, 3).Value = trend.PaymentCount;
                    row++;
                }
            }
            worksheet.Columns().AdjustToContents();
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
        public byte[] GenerateOverdueBooksExcel(IEnumerable<OverdueBookReportDto> data)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Overdue Books Report");
            worksheet.Cell(1, 1).Value = "Book Title";
            worksheet.Cell(1, 2).Value = "Author";
            worksheet.Cell(1, 3).Value = "Barcode";
            worksheet.Cell(1, 4).Value = "User Name";
            worksheet.Cell(1, 5).Value = "User Email";
            worksheet.Cell(1, 6).Value = "Phone";
            worksheet.Cell(1, 7).Value = "Issue Date";
            worksheet.Cell(1, 8).Value = "Due Date";
            worksheet.Cell(1, 9).Value = "Days Overdue";
            worksheet.Cell(1, 10).Value = "Fine Amount";
            var headerRange = worksheet.Range(1, 1, 1, 10);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightCoral;
            int row = 2;
            foreach (var book in data)
            {
                worksheet.Cell(row, 1).Value = book.BookTitle;
                worksheet.Cell(row, 2).Value = book.BookAuthor;
                worksheet.Cell(row, 3).Value = book.Barcode;
                worksheet.Cell(row, 4).Value = book.UserName;
                worksheet.Cell(row, 5).Value = book.UserEmail;
                worksheet.Cell(row, 6).Value = book.UserPhone;
                worksheet.Cell(row, 7).Value = book.IssueDate.ToString("yyyy-MM-dd");
                worksheet.Cell(row, 8).Value = book.DueDate.ToString("yyyy-MM-dd");
                worksheet.Cell(row, 9).Value = book.DaysOverdue;
                worksheet.Cell(row, 10).Value = book.FineAmount;
                row++;
            }
            worksheet.Columns().AdjustToContents();
            worksheet.Row(1).InsertRowsAbove(2);
            worksheet.Cell(1, 1).Value = $"Overdue Books Report - Generated on {DateTime.Now:yyyy-MM-dd HH:mm}";
            worksheet.Cell(1, 1).Style.Font.Bold = true;
            worksheet.Cell(1, 1).Style.Font.FontSize = 14;
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}
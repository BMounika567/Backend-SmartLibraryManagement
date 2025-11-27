using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class AutoFineCalculationService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<AutoFineCalculationService> _logger;
        public AutoFineCalculationService(IServiceProvider serviceProvider, ILogger<AutoFineCalculationService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CalculateOverdueFines();
                    await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in auto fine calculation service");
                    await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
                }
            }
        }
        private async Task CalculateOverdueFines()
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ContextClass>();
            try
            {
                var overdueIssues = await context.BookIssues
                    .Include(i => i.BookCopy)
                    .Where(i => !i.IsReturned && i.DueDate < DateTime.UtcNow)
                    .ToListAsync();
                foreach (var issue in overdueIssues)
                {
                    var overdueDays = (DateTime.UtcNow - issue.DueDate).Days;
                    var finePerDay = 1.0m;
                    var maxFine = 50.0m;
                    var calculatedFine = Math.Min(overdueDays * finePerDay, maxFine);
                    issue.FineAmount = calculatedFine;
                    var existingFinePayment = await context.FinePayments
                        .FirstOrDefaultAsync(fp => fp.BookIssueId == issue.Id);
                    if (existingFinePayment != null)
                    {
                        existingFinePayment.Amount = calculatedFine;
                    }
                    else
                    {
                        var finePayment = new Models.FinePayment
                        {
                            Id = Guid.NewGuid(),
                            UserId = issue.UserId,
                            BookIssueId = issue.Id,
                            Amount = calculatedFine,
                            PaymentMethod = "Offline",
                            Status = "Pending",
                            CreatedDate = DateTime.UtcNow,
                            TenantId = issue.TenantId
                        };
                        await context.FinePayments.AddAsync(finePayment);
                    }
                    try
                    {
                        var user = await context.Users.FindAsync(issue.UserId);
                        var bookId = issue.BookCopy?.BookId;
                        if (user != null && bookId.HasValue)
                        {
                            var book = await context.Books.FindAsync(bookId.Value);
                            if (book != null)
                        {
                            var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
                            var emailSubject = "Library Fine Notice - Smart Library";
                            var emailMessage = $@"
                                <h3 style='color: #dc3545;'>Library Fine Notice</h3>
                                <p>Dear {user.Name},</p>
                                <p>You have been charged a fine for an overdue book:</p>
                                <div style='background: #f8d7da; padding: 15px; border-radius: 5px; margin: 15px 0; border-left: 4px solid #dc3545;'>
                                    <strong>Book:</strong> {book.Title}<br>
                                    <strong>Author:</strong> {book.Author}<br>
                                    <strong>Due Date:</strong> {issue.DueDate:MMM dd, yyyy}<br>
                                    <strong>Days Overdue:</strong> {overdueDays}<br>
                                    <strong>Fine Amount:</strong> ${calculatedFine:F2}
                                </div>
                                <p>Please return the book and pay the fine at your earliest convenience.</p>
                                <p>Visit the library or contact us for payment options.</p>";
                            await emailService.SendEmailAsync(user.Email, emailSubject, emailMessage, user.Name);
                            }
                        }
                    }
                    catch (Exception emailEx)
                    {
                        _logger.LogWarning(emailEx, "Failed to send fine notification email for issue {IssueId}", issue.Id);
                    }
                }
                if (overdueIssues.Any())
                {
                    await context.SaveChangesAsync();
                    _logger.LogInformation($"Processed fines for {overdueIssues.Count} overdue books");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating overdue fines");
            }
        }
    }
}
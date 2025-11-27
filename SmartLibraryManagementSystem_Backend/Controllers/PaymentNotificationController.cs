using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Attributes;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PaymentNotificationController : BaseController
    {
        private readonly ContextClass _context;
        private readonly INotificationService _notificationService;
        private readonly IPaymentReceiptService _receiptService;
        public PaymentNotificationController(ContextClass context, INotificationService notificationService, IPaymentReceiptService receiptService)
        {
            _context = context;
            _notificationService = notificationService;
            _receiptService = receiptService;
        }
        [HttpPost("payment-confirmation/{paymentId}")]
        [Audit("SEND", "PaymentConfirmation")]
        public async Task<IActionResult> SendPaymentConfirmation(Guid paymentId)
        {
            try
            {
                var tenantGuid = GetTenantId();
                var payment = await _context.FinePayments
                    .Include(p => p.User)
                    .Include(p => p.BookIssue)
                        .ThenInclude(bi => bi.BookCopy)
                            .ThenInclude(bc => bc.Book)
                    .FirstOrDefaultAsync(p => p.Id == paymentId && p.TenantId == tenantGuid);
                if (payment == null)
                    return NotFound(new { success = false, message = "Payment not found" });
                var receiptId = $"RCP-{DateTime.UtcNow:yyyyMMdd}-{payment.Id.ToString()[..8].ToUpper()}";
                await _notificationService.SendPaymentConfirmationAsync(
                    payment.User.Email, 
                    payment.User.PhoneNumber, 
                    payment.User.Name,
                    payment.Amount,
                    payment.PaymentMethod,
                    receiptId);
                var receiptContent = await _receiptService.GenerateReceiptAsync(payment, payment.User, payment.BookIssue);
                await _receiptService.SendReceiptEmailAsync(payment.User.Email, payment.User.Name, receiptContent, receiptId);
                return Ok(new { success = true, message = "Payment confirmation sent successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("fine-reminders")]
        [Audit("SEND", "FineReminders")]
        public async Task<IActionResult> SendFineReminders()
        {
            try
            {
                var tenantGuid = GetTenantId();
                var usersWithFines = await _context.BookIssues
                    .Include(bi => bi.User)
                    .Where(bi => bi.TenantId == tenantGuid && 
                                bi.ReturnDate == null && 
                                bi.DueDate < DateTime.UtcNow &&
                                bi.FineAmount > 0)
                    .GroupBy(bi => bi.UserId)
                    .Select(g => new {
                        User = g.First().User,
                        TotalFines = g.Sum(bi => bi.FineAmount),
                        OverdueBooks = g.Count()
                    })
                    .ToListAsync();
                foreach (var userFine in usersWithFines)
                {
                    await _notificationService.SendFinePaymentReminderAsync(
                        userFine.User.Email,
                        userFine.User.PhoneNumber,
                        userFine.User.Name,
                        userFine.TotalFines,
                        userFine.OverdueBooks);
                }
                return Ok(new { success = true, message = $"Fine reminders sent to {usersWithFines.Count} users" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("membership-reminders")]
        [Audit("SEND", "MembershipReminders")]
        public async Task<IActionResult> SendMembershipReminders()
        {
            try
            {
                var tenantGuid = GetTenantId();
                var settings = await _context.LibrarySettings.FirstOrDefaultAsync(s => s.TenantId == tenantGuid);
                if (settings == null || settings.MembershipFee <= 0)
                    return BadRequest(new { success = false, message = "No membership fee configured" });
                var users = await _context.Users
                    .Where(u => u.TenantId == tenantGuid && u.IsApprovedByAdmin)
                    .ToListAsync();
                var dueDate = DateTime.UtcNow.AddDays(30);
                foreach (var user in users)
                {
                    await _notificationService.SendMembershipFeeReminderAsync(
                        user.Email,
                        user.PhoneNumber,
                        user.Name,
                        settings.MembershipFee,
                        dueDate);
                }
                return Ok(new { success = true, message = $"Membership reminders sent to {users.Count} users" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}
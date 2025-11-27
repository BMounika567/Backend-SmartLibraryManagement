using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.DTOs.BookIssue;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Services;
using System.Text.Json;
using System.Reflection;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BookIssueController : BaseController
    {
        private readonly IBookIssueService _service;
        public BookIssueController(IBookIssueService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllIssues()
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetAllAsync(tenantId);
                var sanitizedResult = result.Select(x => new {
                    x.Id,
                    x.BookCopyId,
                    x.BookId,
                    x.BookTitle,
                    x.BookAuthor,
                    x.BookISBN,
                    x.CopyNumber,
                    x.IssueDate,
                    x.DueDate,
                    x.ReturnDate,
                    x.FineAmount,
                    x.IsOverdue,
                    x.DaysOverdue,
                    x.Notes,
                    x.CreatedDate,
                    Status = x.ReturnDate == null ? "Issued" : "Returned"
                });
                return Ok(new { success = true, data = sanitizedResult });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetAllAsync(tenantId);
                var sanitizedResult = result.Select(x => new {
                    x.Id,
                    x.BookCopyId,
                    x.BookId,
                    x.BookTitle,
                    x.BookAuthor,
                    x.BookISBN,
                    x.CopyNumber,
                    x.IssueDate,
                    x.DueDate,
                    x.ReturnDate,
                    x.FineAmount,
                    x.IsOverdue,
                    x.DaysOverdue,
                    x.Notes,
                    x.CreatedDate,
                    Status = x.ReturnDate == null ? "Issued" : "Returned"
                });
                return Ok(new { success = true, data = sanitizedResult });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-user-books")]
        public async Task<IActionResult> GetUserBooks()
        {
            try
            {
                var userId = GetUserId();
                var tenantId = GetTenantId();
                var result = await _service.GetByUserIdAsync(userId, tenantId);
                var sanitizedResult = result.Select(x => new {
                    x.Id,
                    x.BookCopyId,
                    x.BookId,
                    x.BookTitle,
                    x.BookAuthor,
                    x.BookISBN,
                    x.CopyNumber,
                    x.IssueDate,
                    x.DueDate,
                    x.ReturnDate,
                    x.FineAmount,
                    x.IsOverdue,
                    x.DaysOverdue,
                    x.Notes,
                    x.CreatedDate,
                    Status = x.ReturnDate == null ? "Issued" : "Returned"
                });
                return Ok(new { success = true, data = sanitizedResult });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-user-statistics")]
        public async Task<IActionResult> GetUserStatistics([FromBody] GetUserStatisticsDto dto)
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetUserStatisticsAsync(dto.UserId, tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveIssuesGet()
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetActiveIssuesAsync(tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-active")]
        public async Task<IActionResult> GetActiveIssues()
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetActiveIssuesAsync(tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("overdue")]
        public async Task<IActionResult> GetOverdueIssuesGet()
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetOverdueIssuesAsync(tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserBooksGet(Guid userId)
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetByUserIdAsync(userId, tenantId);
                var sanitizedResult = result.Select(x => new {
                    x.Id,
                    x.BookCopyId,
                    x.BookId,
                    x.BookTitle,
                    x.BookAuthor,
                    x.BookISBN,
                    x.CopyNumber,
                    x.IssueDate,
                    x.DueDate,
                    x.ReturnDate,
                    x.FineAmount,
                    x.IsOverdue,
                    x.DaysOverdue,
                    x.Notes,
                    x.CreatedDate,
                    Status = x.ReturnDate == null ? "Issued" : "Returned"
                });
                return Ok(new { success = true, data = sanitizedResult });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("user/{userId}/statistics")]
        public async Task<IActionResult> GetUserStatisticsGet(Guid userId)
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetUserStatisticsAsync(userId, tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-overdue")]
        public async Task<IActionResult> GetOverdueIssues()
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetOverdueIssuesAsync(tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-by-id")]
        public async Task<IActionResult> GetById([FromBody] GetBookIssueByIdDto dto)
        {
            try
            {
                var result = await _service.GetByIdAsync(dto.Id);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("issue")]
        public async Task<IActionResult> Create([FromBody] CreateBookIssueDto dto, [FromServices] BookReminderService reminderService)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var tenantId = GetTenantId();
                var result = await _service.CreateAsync(dto, tenantId);
                _ = Task.Run(async () => await reminderService.CheckAndSendRemindersAsync());
                return Ok(new { success = true, data = result, message = "Book issued successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("issue-by-barcode")]
        public async Task<IActionResult> IssueByBarcode([FromBody] IssueBookByBarcodeDto dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var tenantId = GetTenantId();
                var result = await _service.IssueBookByBarcodeAsync(dto, tenantId);
                return Ok(new { success = true, data = result, message = "Book issued successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("return")]
        public async Task<IActionResult> ReturnBook([FromBody] ReturnBookDto dto, [FromServices] SmartLibraryManagementSystem_Backend.Data.ContextClass context)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var bookIssue = await context.BookIssues
                    .Include(bi => bi.BookCopy)
                    .ThenInclude(bc => bc.Book)
                    .FirstOrDefaultAsync(bi => bi.Id == dto.BookIssueId);
                if (bookIssue == null)
                    return NotFound(new { success = false, message = "Book issue not found" });
                decimal fineAmount = 0;
                if (bookIssue.DueDate < DateTime.UtcNow)
                {
                    var overdueDays = (DateTime.UtcNow - bookIssue.DueDate).Days;
                    var finePerDay = 1.0m;
                    var maxFine = 50.0m;
                    fineAmount = Math.Min(overdueDays * finePerDay, maxFine);
                    bookIssue.FineAmount = fineAmount;
                }
                if (fineAmount > 0)
                {
                    await context.SaveChangesAsync();
                    return Ok(new { 
                        success = false, 
                        requiresPayment = true,
                        fineAmount = fineAmount,
                        overdueDays = (DateTime.UtcNow - bookIssue.DueDate).Days,
                        bookTitle = bookIssue.BookCopy?.Book?.Title,
                        message = $"Fine of ${fineAmount:F2} must be paid before returning this book",
                        bookIssueId = dto.BookIssueId
                    });
                }
                var result = await _service.ReturnBookAsync(dto);
                return Ok(new { success = true, data = result, message = "Book returned successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("process-online-payment")]
        public async Task<IActionResult> ProcessOnlinePayment([FromBody] ProcessOnlinePaymentDto dto, [FromServices] SmartLibraryManagementSystem_Backend.Data.ContextClass context)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var paymentId = Guid.NewGuid().ToString();
                var bookIssue = await context.BookIssues.FindAsync(dto.BookIssueId);
                if (bookIssue == null)
                    return NotFound(new { success = false, message = "Book issue not found" });
                var payment = new SmartLibraryManagementSystem_Backend.Models.FinePayment
                {
                    Id = Guid.NewGuid(),
                    UserId = bookIssue.UserId,
                    BookIssueId = dto.BookIssueId,
                    Amount = dto.Amount,
                    PaymentMethod = dto.PaymentMethod,
                    PaymentDate = DateTime.UtcNow,
                    TransactionId = dto.TransactionId,
                    Status = "Completed",
                    PaymentType = "Online"
                };
                context.FinePayments.Add(payment);
                await context.SaveChangesAsync();
                return Ok(new { 
                    success = true, 
                    paymentId = payment.Id,
                    transactionId = dto.TransactionId,
                    message = "Payment processed successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("process-offline-payment")]
        public async Task<IActionResult> ProcessOfflinePayment([FromBody] ProcessOfflinePaymentDto dto, [FromServices] SmartLibraryManagementSystem_Backend.Data.ContextClass context)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var bookIssue = await context.BookIssues.FindAsync(dto.BookIssueId);
                if (bookIssue == null)
                    return NotFound(new { success = false, message = "Book issue not found" });
                var payment = new SmartLibraryManagementSystem_Backend.Models.FinePayment
                {
                    Id = Guid.NewGuid(),
                    UserId = bookIssue.UserId,
                    BookIssueId = dto.BookIssueId,
                    Amount = dto.Amount,
                    PaymentMethod = "Cash",
                    PaymentDate = DateTime.UtcNow,
                    ReceiptId = dto.ReceiptId,
                    LibrarianId = dto.LibrarianId,
                    Status = "Completed",
                    PaymentType = "Offline",
                    Notes = dto.Notes
                };
                context.FinePayments.Add(payment);
                await context.SaveChangesAsync();
                return Ok(new { 
                    success = true, 
                    paymentId = payment.Id,
                    receiptId = dto.ReceiptId,
                    message = "Offline payment recorded successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("generate-qr-payment")]
        public async Task<IActionResult> GenerateQRPayment([FromBody] GenerateQRPaymentDto request)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var qrData = new {
                    merchantId = "LIBRARY001",
                    amount = request.Amount,
                    currency = "INR",
                    transactionId = Guid.NewGuid().ToString(),
                    description = $"Library Fine Payment - ₹{request.Amount}"
                };
                return Ok(new { 
                    success = true, 
                    qrData = qrData,
                    message = "QR code generated successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("return-with-payment")]
        public async Task<IActionResult> ReturnBookWithPayment([FromBody] ReturnBookWithPaymentDto dto, [FromServices] SmartLibraryManagementSystem_Backend.Data.ContextClass context, [FromServices] BookReminderService reminderService)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var payment = await context.FinePayments
                    .FirstOrDefaultAsync(p => p.BookIssueId == dto.BookIssueId && p.Status == "Completed");
                if (payment == null)
                    return BadRequest(new { success = false, message = "Payment not found or not completed" });
                var result = await _service.ReturnBookAsync(new ReturnBookDto { BookIssueId = dto.BookIssueId });
                var bookIssue = await context.BookIssues
                    .Include(bi => bi.BookCopy)
                    .ThenInclude(bc => bc.Book)
                    .Include(bi => bi.User)
                    .FirstOrDefaultAsync(bi => bi.Id == dto.BookIssueId);
                var receipt = new {
                    receiptId = payment.Id.ToString(),
                    bookTitle = bookIssue?.BookCopy?.Book?.Title,
                    memberName = bookIssue?.User?.Name,
                    issueDate = bookIssue?.IssueDate,
                    dueDate = bookIssue?.DueDate,
                    returnDate = DateTime.UtcNow,
                    overdueDays = (DateTime.UtcNow - bookIssue.DueDate).Days,
                    fineAmount = payment.Amount,
                    paymentMethod = payment.PaymentMethod,
                    paymentReceiptNumber = payment.ReceiptId ?? payment.TransactionId,
                    paymentDate = payment.PaymentDate
                };
                try
                {
                    var emailService = HttpContext.RequestServices.GetRequiredService<SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface.IEmailService>();
                    await SendEmailReceipt(bookIssue.User.Email, receipt, emailService);
                }
                catch (Exception emailEx)
                {
                }
                _ = Task.Run(async () => await reminderService.CheckAndSendRemindersAsync());
                return Ok(new { 
                    success = true, 
                    data = result, 
                    receipt = receipt,
                    message = "Fine paid and book returned successfully. Receipt sent to email."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("email-receipt")]
        public async Task<IActionResult> EmailReceipt([FromBody] EmailReceiptDto dto, [FromServices] SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface.IEmailService emailService)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                await SendEmailReceipt(dto.Email, dto.Receipt, emailService);
                return Ok(new { 
                    success = true, 
                    message = "Receipt sent to email successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        private async Task SendEmailReceipt(string email, object receipt, SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface.IEmailService emailService)
        {
            try
            {
                var pdfBytes = GenerateReceiptPdf(receipt);
                var emailContent = $@"
                    <h2>Library Payment Receipt</h2>
                    <p>Dear Member,</p>
                    <p>Thank you for your payment. Please find your receipt attached as a PDF file.</p>
                    <p>You can download and save this receipt for your records.</p>
                    <p>Thank you for using our library!</p>";
                var result = await SendEmailWithAttachment(email, "Library Payment Receipt", emailContent, pdfBytes, "Receipt.pdf");
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        private byte[] GenerateReceiptPdf(object receipt)
        {
            var receiptData = System.Text.Json.JsonSerializer.Deserialize<dynamic>(System.Text.Json.JsonSerializer.Serialize(receipt));
            var html = $@"
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; margin: 20px; }}
                        .header {{ text-align: center; color: #2c3e50; }}
                        .receipt-box {{ border: 2px solid #3498db; padding: 20px; margin: 20px 0; }}
                        .row {{ display: flex; justify-content: space-between; margin: 10px 0; }}
                        .label {{ font-weight: bold; }}
                        .footer {{ text-align: center; margin-top: 30px; color: #7f8c8d; }}
                    </style>
                </head>
                <body>
                    <div class='header'>
                        <h1>Smart Library Management System</h1>
                        <h2>Payment Receipt</h2>
                    </div>
                    <div class='receipt-box'>
                        <div class='row'><span class='label'>Receipt ID:</span> <span>{receiptData.GetProperty("receiptId")}</span></div>
                        <div class='row'><span class='label'>Book Title:</span> <span>{receiptData.GetProperty("bookTitle")}</span></div>
                        <div class='row'><span class='label'>Member Name:</span> <span>{receiptData.GetProperty("memberName")}</span></div>
                        <div class='row'><span class='label'>Issue Date:</span> <span>{DateTime.Parse(receiptData.GetProperty("issueDate").GetString()):MMM dd, yyyy}</span></div>
                        <div class='row'><span class='label'>Due Date:</span> <span>{DateTime.Parse(receiptData.GetProperty("dueDate").GetString()):MMM dd, yyyy}</span></div>
                        <div class='row'><span class='label'>Return Date:</span> <span>{DateTime.Parse(receiptData.GetProperty("returnDate").GetString()):MMM dd, yyyy}</span></div>
                        <div class='row'><span class='label'>Overdue Days:</span> <span>{receiptData.GetProperty("overdueDays")}</span></div>
                        <div class='row'><span class='label'>Fine Amount:</span> <span>${receiptData.GetProperty("fineAmount")}</span></div>
                        <div class='row'><span class='label'>Payment Method:</span> <span>{receiptData.GetProperty("paymentMethod")}</span></div>
                        <div class='row'><span class='label'>Transaction ID:</span> <span>{receiptData.GetProperty("paymentReceiptNumber")}</span></div>
                        <div class='row'><span class='label'>Payment Date:</span> <span>{DateTime.Parse(receiptData.GetProperty("paymentDate").GetString()):MMM dd, yyyy HH:mm}</span></div>
                    </div>
                    <div class='footer'>
                        <p>This is a computer-generated receipt.</p>
                        <p>Generated on: {DateTime.Now:MMM dd, yyyy HH:mm}</p>
                    </div>
                </body>
                </html>";
            return System.Text.Encoding.UTF8.GetBytes(html);
        }
        private async Task<bool> SendEmailWithAttachment(string toEmail, string subject, string message, byte[] attachmentBytes, string attachmentName)
        {
            try
            {
                var email = new MimeKit.MimeMessage();
                email.From.Add(new MimeKit.MailboxAddress("Smart Library System", "mounikamouneee111@gmail.com"));
                email.To.Add(new MimeKit.MailboxAddress(toEmail, toEmail));
                email.Subject = subject;
                var multipart = new MimeKit.Multipart("mixed");
                var bodyBuilder = new MimeKit.BodyBuilder { HtmlBody = message };
                multipart.Add(bodyBuilder.ToMessageBody());
                var attachment = new MimeKit.MimePart("application", "pdf")
                {
                    Content = new MimeKit.MimeContent(new MemoryStream(attachmentBytes)),
                    ContentDisposition = new MimeKit.ContentDisposition(MimeKit.ContentDisposition.Attachment),
                    ContentTransferEncoding = MimeKit.ContentEncoding.Base64,
                    FileName = attachmentName
                };
                multipart.Add(attachment);
                email.Body = multipart;
                using var smtp = new MailKit.Net.Smtp.SmtpClient();
                smtp.ServerCertificateValidationCallback = (s, c, h, e) => true;
                await smtp.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync("mounikamouneee111@gmail.com", "qoyphvpbjxmnogdo");
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] UpdateBookIssueDto dto)
        {
            try
            {
                var result = await _service.UpdateAsync(dto);
                return Ok(new { success = true, data = result, message = "Book issue updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("delete")]
        public async Task<IActionResult> Delete([FromBody] DeleteBookIssueDto dto)
        {
            try
            {
                var result = await _service.DeleteAsync(dto.Id);
                if (!result) return NotFound(new { success = false, message = "Book issue not found" });
                return Ok(new { success = true, message = "Book issue deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("test-reminders")]
        public async Task<IActionResult> TestReminders([FromServices] BookReminderService reminderService)
        {
            try
            {
                await reminderService.CheckAndSendRemindersAsync();
                return Ok(new { success = true, message = "Reminder test completed. Check console logs." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
    public class GetUserStatisticsDto
    {
        public Guid UserId { get; set; }
    }
    public class GetBookIssueByIdDto
    {
        public Guid Id { get; set; }
    }
}
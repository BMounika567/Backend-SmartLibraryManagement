using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.DTOs.Payment
{
    public class PaymentReceiptDto
    {
        public string ReceiptId { get; set; }
        public string BookTitle { get; set; }
        public string MemberName { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public int OverdueDays { get; set; }
        public decimal FineAmount { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentReceiptNumber { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}
namespace SmartLibraryManagementSystem_Backend.DTOs.BookIssue
{
    public class BookIssueDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? UserName { get; set; }
        public string? UserEmail { get; set; }
        public Guid BookCopyId { get; set; }
        public Guid? BookId { get; set; }
        public string? BookTitle { get; set; }
        public string? BookAuthor { get; set; }
        public string? BookISBN { get; set; }
        public int CopyNumber { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal? FineAmount { get; set; }
        public bool IsOverdue => ReturnDate == null && DateTime.UtcNow > DueDate;
        public int DaysOverdue => IsOverdue ? (DateTime.UtcNow - DueDate).Days : 0;
        public string? Notes { get; set; }
        public DateTime CreatedDate { get; set; }
    }
    public class CreateBookIssueDto
    {
        [Required(ErrorMessage = "User ID is required")]
        public Guid UserId { get; set; }
        [Required(ErrorMessage = "Book Copy ID is required")]
        public Guid BookCopyId { get; set; }
        [Required(ErrorMessage = "Due date is required")]
        public DateTime DueDate { get; set; }
        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
        public string? Notes { get; set; }
    }
    public class IssueBookByBarcodeDto
    {
        [Required(ErrorMessage = "User ID is required")]
        public Guid UserId { get; set; }
        [Required(ErrorMessage = "Barcode is required")]
        [StringLength(50, ErrorMessage = "Barcode cannot exceed 50 characters")]
        public string Barcode { get; set; }
        [Required(ErrorMessage = "Due date is required")]
        public DateTime DueDate { get; set; }
        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
        public string? Notes { get; set; }
    }
    public class ReturnBookDto
    {
        [Required]
        public Guid BookIssueId { get; set; }
        public DateTime? ReturnDate { get; set; } = DateTime.UtcNow;
        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
        public string? ReturnNotes { get; set; }
    }
    public class UpdateBookIssueDto
    {
        [Required]
        public Guid Id { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal? FineAmount { get; set; }
        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
        public string? Notes { get; set; }
    }
    public class ReturnBookWithPaymentDto
    {
        [Required]
        public Guid BookIssueId { get; set; }
        [Required]
        public decimal PaymentAmount { get; set; }
        [Required]
        public string PaymentMethod { get; set; }
        public string? PaymentReceiptId { get; set; }
        public string? OnlinePaymentId { get; set; }
        public DateTime? ReturnDate { get; set; } = DateTime.UtcNow;
        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
        public string? ReturnNotes { get; set; }
    }
    public class ProcessOnlinePaymentDto
    {
        [Required]
        public Guid BookIssueId { get; set; }
        [Required]
        public decimal Amount { get; set; }
        [Required]
        public string PaymentMethod { get; set; }
        [Required]
        public string TransactionId { get; set; }
    }
    public class ProcessOfflinePaymentDto
    {
        [Required]
        public Guid BookIssueId { get; set; }
        [Required]
        public decimal Amount { get; set; }
        [Required]
        public string ReceiptId { get; set; }
        [Required]
        public Guid LibrarianId { get; set; }
        public string? Notes { get; set; }
    }
    public class GenerateQRPaymentDto
    {
        [Required]
        public Guid BookIssueId { get; set; }
        [Required]
        public decimal Amount { get; set; }
        [Required]
        public string PaymentMethod { get; set; }
    }
    public class EmailReceiptDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public object Receipt { get; set; }
    }
    public class DeleteBookIssueDto
    {
        [Required]
        public Guid Id { get; set; }
    }
}
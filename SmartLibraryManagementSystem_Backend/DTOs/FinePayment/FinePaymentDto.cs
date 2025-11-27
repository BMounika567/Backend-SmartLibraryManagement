using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.DTOs.FinePayment
{
    public class FinePaymentDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? UserName { get; set; }
        public string? UserEmail { get; set; }
        public Guid BookIssueId { get; set; }
        public string? BookTitle { get; set; }
        public string? BookAuthor { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; }
        public DateTime? PaymentDate { get; set; }
        public bool IsPaid => Status == "Paid";
        public bool IsPending => Status == "Pending";
        public DateTime CreatedDate { get; set; }
    }
    public class CreateFinePaymentDto
    {
        [Required(ErrorMessage = "User ID is required")]
        public Guid UserId { get; set; }
        [Required(ErrorMessage = "Book Issue ID is required")]
        public Guid BookIssueId { get; set; }
        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, 10000, ErrorMessage = "Amount must be between 0.01 and 10000")]
        public decimal Amount { get; set; }
        [StringLength(20, ErrorMessage = "Payment method cannot exceed 20 characters")]
        public string PaymentMethod { get; set; } = "Offline";
    }
    public class UpdateFinePaymentDto
    {
        [Required]
        public Guid Id { get; set; }
        [Range(0.01, 10000, ErrorMessage = "Amount must be between 0.01 and 10000")]
        public decimal? Amount { get; set; }
        [StringLength(20, ErrorMessage = "Payment method cannot exceed 20 characters")]
        public string? PaymentMethod { get; set; }
        [StringLength(20, ErrorMessage = "Status cannot exceed 20 characters")]
        public string? Status { get; set; }
    }
    public class ProcessPaymentDto
    {
        [Required]
        public Guid PaymentId { get; set; }
        [StringLength(20, ErrorMessage = "Payment method cannot exceed 20 characters")]
        public string PaymentMethod { get; set; } = "Offline";
        public DateTime? PaymentDate { get; set; } = DateTime.UtcNow;
    }
    public class PayFineDto
    {
        [Required]
        [StringLength(20, ErrorMessage = "Payment method cannot exceed 20 characters")]
        public string PaymentMethod { get; set; } = "Cash";
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    }
}
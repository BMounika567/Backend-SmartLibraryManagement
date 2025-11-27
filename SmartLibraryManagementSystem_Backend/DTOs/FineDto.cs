using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.DTOs
{
    public class CalculateFineDto
    {
        [Required]
        public Guid BookIssueId { get; set; }
        public decimal FinePerDay { get; set; } = 1.00m;
        public decimal MaxFineAmount { get; set; } = 50.00m;
    }
    public class PayFineDto
    {
        [Required]
        public Guid BookIssueId { get; set; }
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Payment amount must be greater than 0")]
        public decimal PaymentAmount { get; set; }
        [Required]
        public string PaymentMethod { get; set; } = "Cash";
        public string? Notes { get; set; }
    }
    public class WaiveFineDto
    {
        [Required]
        public string WaiverReason { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
    public class AdjustFineDto
    {
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Amount must be non-negative")]
        public decimal NewAmount { get; set; }
        [Required]
        public string Reason { get; set; } = string.Empty;
    }
}
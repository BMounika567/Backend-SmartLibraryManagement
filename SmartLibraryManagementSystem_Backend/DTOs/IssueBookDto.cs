using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.DTOs
{
    public class IssueBookDto
    {
        [Required]
        public string BookCopyBarcode { get; set; } = string.Empty;
        [Required]
        public Guid MemberId { get; set; }
        public int IssueDurationDays { get; set; } = 14;
        public string? Notes { get; set; }
    }
    public class ReturnBookDto
    {
        [Required]
        public string BookCopyBarcode { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
    public class RenewBookDto
    {
        public int ExtensionDays { get; set; } = 14;
        public string? Notes { get; set; }
    }
}
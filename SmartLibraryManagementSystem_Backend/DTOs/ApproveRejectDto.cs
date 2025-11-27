using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.DTOs
{
    public class ApproveRejectDto
    {
        [Required]
        public bool IsApproved { get; set; }
        public string? Reason { get; set; }
    }
}
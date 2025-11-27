using SmartLibraryManagementSystem_Backend.Models.Base;
using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.Models
{
    public class LibraryRegistrationRequest : BaseEntity
    {
        [Required, MaxLength(100)]
        public string LibraryName { get; set; }
        [Required, MaxLength(20)]
        public string LibraryCode { get; set; }
        [MaxLength(200)]
        public string Address { get; set; }
        [MaxLength(15)]
        public string Phone { get; set; }
        [Required, MaxLength(100)]
        public string AdminName { get; set; }
        [Required, MaxLength(120)]
        public string AdminEmail { get; set; }
        [Required]
        public string AdminPassword { get; set; }
        public string? Description { get; set; }
        public string? LogoUrl { get; set; }
        public RequestStatus Status { get; set; } = RequestStatus.Pending;
        public string? RejectionReason { get; set; }
        public Guid? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public User? ApprovedByUser { get; set; }
    }
    public enum RequestStatus
    {
        Pending,
        Approved,
        Rejected
    }
}
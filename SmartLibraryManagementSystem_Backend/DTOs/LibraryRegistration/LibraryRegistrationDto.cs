using System.ComponentModel.DataAnnotations;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.DTOs.LibraryRegistration
{
    public class LibraryRegistrationDto
    {
        [Required(ErrorMessage = "Library name is required")]
        [StringLength(100, ErrorMessage = "Library name cannot exceed 100 characters")]
        public string LibraryName { get; set; }
        [Required(ErrorMessage = "Library code is required")]
        [StringLength(20, ErrorMessage = "Library code cannot exceed 20 characters")]
        public string LibraryCode { get; set; }
        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
        public string? Address { get; set; }
        [StringLength(15, ErrorMessage = "Phone cannot exceed 15 characters")]
        public string? Phone { get; set; }
        [Required(ErrorMessage = "Admin name is required")]
        [StringLength(100, ErrorMessage = "Admin name cannot exceed 100 characters")]
        public string AdminName { get; set; }
        [Required(ErrorMessage = "Admin email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(120, ErrorMessage = "Admin email cannot exceed 120 characters")]
        public string AdminEmail { get; set; }
        [Required(ErrorMessage = "Admin password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters")]
        public string AdminPassword { get; set; }
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }
        [StringLength(200, ErrorMessage = "Logo URL cannot exceed 200 characters")]
        public string? LogoUrl { get; set; }
    }
    public class LibraryRegistrationResponseDto
    {
        public Guid Id { get; set; }
        public string LibraryName { get; set; }
        public string LibraryCode { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string AdminName { get; set; }
        public string AdminEmail { get; set; }
        public string? Description { get; set; }
        public string? LogoUrl { get; set; }
        public RequestStatus Status { get; set; }
        public string? RejectionReason { get; set; }
        public Guid? ApprovedBy { get; set; }
        public string? ApprovedByName { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsPending => Status == RequestStatus.Pending;
        public bool IsApproved => Status == RequestStatus.Approved;
        public bool IsRejected => Status == RequestStatus.Rejected;
    }
    public class UpdateLibraryRegistrationDto
    {
        [Required]
        public Guid Id { get; set; }
        [StringLength(100, ErrorMessage = "Library name cannot exceed 100 characters")]
        public string? LibraryName { get; set; }
        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
        public string? Address { get; set; }
        [StringLength(15, ErrorMessage = "Phone cannot exceed 15 characters")]
        public string? Phone { get; set; }
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }
        [StringLength(200, ErrorMessage = "Logo URL cannot exceed 200 characters")]
        public string? LogoUrl { get; set; }
    }
}
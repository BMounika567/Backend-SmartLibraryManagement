using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.DTOs
{
    public class CreateLibraryDto
    {
        [Required(ErrorMessage = "Library name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Library code is required")]
        [StringLength(20, ErrorMessage = "Code cannot exceed 20 characters")]
        public string Code { get; set; }
        [StringLength(100, ErrorMessage = "Email domain cannot exceed 100 characters")]
        public string? EmailDomain { get; set; }
        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
        public string? Address { get; set; }
        [StringLength(15, ErrorMessage = "Phone cannot exceed 15 characters")]
        public string? Phone { get; set; }
        [StringLength(300, ErrorMessage = "Logo URL cannot exceed 300 characters")]
        public string? LogoUrl { get; set; }
    }
}
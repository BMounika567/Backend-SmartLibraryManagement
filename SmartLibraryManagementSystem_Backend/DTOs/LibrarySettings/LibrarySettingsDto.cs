using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.DTOs.LibrarySettings
{
    public class LibrarySettingsDto
    {
        public Guid Id { get; set; }
        public int MaxBooksAllowed { get; set; }
        public int MaxDaysAllowed { get; set; }
        public decimal FinePerDay { get; set; }
        public decimal MembershipFee { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class CreateLibrarySettingsDto
    {
        [Required(ErrorMessage = "Max books allowed is required")]
        [Range(1, 50, ErrorMessage = "Max books allowed must be between 1 and 50")]
        public int MaxBooksAllowed { get; set; } = 3;
        [Required(ErrorMessage = "Max days allowed is required")]
        [Range(1, 365, ErrorMessage = "Max days allowed must be between 1 and 365")]
        public int MaxDaysAllowed { get; set; } = 14;
        [Required(ErrorMessage = "Fine per day is required")]
        [Range(0, 1000, ErrorMessage = "Fine per day must be between 0 and 1000")]
        public decimal FinePerDay { get; set; } = 5;
        [Required(ErrorMessage = "Membership fee is required")]
        [Range(0, 10000, ErrorMessage = "Membership fee must be between 0 and 10000")]
        public decimal MembershipFee { get; set; } = 0;
    }
    public class UpdateLibrarySettingsDto
    {
        [Range(1, 50, ErrorMessage = "Max books allowed must be between 1 and 50")]
        public int? MaxBooksAllowed { get; set; }
        [Range(1, 365, ErrorMessage = "Max days allowed must be between 1 and 365")]
        public int? MaxDaysAllowed { get; set; }
        [Range(0, 1000, ErrorMessage = "Fine per day must be between 0 and 1000")]
        public decimal? FinePerDay { get; set; }
        [Range(0, 10000, ErrorMessage = "Membership fee must be between 0 and 10000")]
        public decimal? MembershipFee { get; set; }
    }
}
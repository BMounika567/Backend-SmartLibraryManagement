using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.DTOs
{
    public class SimpleBookDto
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; }
        [Required(ErrorMessage = "Author is required")]
        [StringLength(100, ErrorMessage = "Author cannot exceed 100 characters")]
        public string Author { get; set; }
        [Required(ErrorMessage = "ISBN is required")]
        [StringLength(20, ErrorMessage = "ISBN cannot exceed 20 characters")]
        public string ISBN { get; set; }
        [Required(ErrorMessage = "Category ID is required")]
        public Guid CategoryId { get; set; }
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }
        [Required(ErrorMessage = "Total copies is required")]
        [Range(1, 1000, ErrorMessage = "Total copies must be between 1 and 1000")]
        public int TotalCopies { get; set; }
        [Required(ErrorMessage = "Publish year is required")]
        [Range(1000, 2030, ErrorMessage = "Invalid publish year")]
        public int PublishYear { get; set; }
        [StringLength(50, ErrorMessage = "Shelf number cannot exceed 50 characters")]
        public string? ShelfNumber { get; set; }
        [StringLength(100, ErrorMessage = "Section cannot exceed 100 characters")]
        public string? Section { get; set; }
        [StringLength(200, ErrorMessage = "Cover image URL cannot exceed 200 characters")]
        public string? CoverImageUrl { get; set; }
    }
}
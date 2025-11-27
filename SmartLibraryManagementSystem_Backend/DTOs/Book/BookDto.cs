using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.DTOs.Book
{
    public class BookDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public Guid CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public string? Description { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public int PublishYear { get; set; }
        public string? ShelfNumber { get; set; }
        public string? Section { get; set; }
        public string? CoverImageUrl { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class CreateBookDto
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
        [StringLength(10, ErrorMessage = "Language cannot exceed 10 characters")]
        public string? Language { get; set; } = "English";
    }
    public class UpdateBookDto
    {
        [Required]
        public Guid Id { get; set; }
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
    public class GetBookDto
    {
        [Required]
        public Guid Id { get; set; }
    }
    public class DeleteBookDto
    {
        [Required]
        public Guid Id { get; set; }
    }
}
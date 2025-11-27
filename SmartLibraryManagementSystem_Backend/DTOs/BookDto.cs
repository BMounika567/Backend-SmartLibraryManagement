using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.DTOs
{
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
        [StringLength(10, ErrorMessage = "Floor cannot exceed 10 characters")]
        public string? Floor { get; set; }
        [StringLength(20, ErrorMessage = "Aisle cannot exceed 20 characters")]
        public string? Aisle { get; set; }
        [StringLength(50, ErrorMessage = "Location notes cannot exceed 50 characters")]
        public string? LocationNotes { get; set; }
        [StringLength(100, ErrorMessage = "Publisher cannot exceed 100 characters")]
        public string? Publisher { get; set; }
        [StringLength(20, ErrorMessage = "Edition cannot exceed 20 characters")]
        public string? Edition { get; set; }
        [StringLength(10, ErrorMessage = "Language cannot exceed 10 characters")]
        public string? Language { get; set; } = "English";
        [Range(1, 10000, ErrorMessage = "Page count must be between 1 and 10000")]
        public int? PageCount { get; set; }
        public List<Guid>? TagIds { get; set; } = new List<Guid>();
    }
    public class UpdateBookDto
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
    public class CreateCategoryDto
    {
        [Required(ErrorMessage = "Category name is required")]
        [StringLength(100, ErrorMessage = "Category name cannot exceed 100 characters")]
        public string Name { get; set; }
    }
    public class CreateTagDto
    {
        [Required(ErrorMessage = "Tag name is required")]
        [StringLength(50, ErrorMessage = "Tag name cannot exceed 50 characters")]
        public string Name { get; set; }
        [StringLength(100, ErrorMessage = "Description cannot exceed 100 characters")]
        public string? Description { get; set; }
        [StringLength(7, ErrorMessage = "Color must be a valid hex code")]
        public string? Color { get; set; }
    }
    public class CreateBookCopyDto
    {
        [Required(ErrorMessage = "Book ID is required")]
        public Guid BookId { get; set; }
        [Required(ErrorMessage = "Number of copies is required")]
        [Range(1, 100, ErrorMessage = "Number of copies must be between 1 and 100")]
        public int NumberOfCopies { get; set; }
        [StringLength(20, ErrorMessage = "Condition cannot exceed 20 characters")]
        public string? Condition { get; set; } = "Good";
        [StringLength(200, ErrorMessage = "Notes cannot exceed 200 characters")]
        public string? Notes { get; set; }
    }
    public class BookSearchDto
    {
        public string? SearchTerm { get; set; }
        public Guid? CategoryId { get; set; }
        public List<Guid>? TagIds { get; set; }
        public string? Author { get; set; }
        public string? Language { get; set; }
        public int? PublishYearFrom { get; set; }
        public int? PublishYearTo { get; set; }
        public bool? AvailableOnly { get; set; } = false;
    }
}
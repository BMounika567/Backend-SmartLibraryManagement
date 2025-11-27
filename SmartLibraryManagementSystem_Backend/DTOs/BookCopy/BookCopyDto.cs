using System.ComponentModel.DataAnnotations;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.DTOs.BookCopy
{
    public class BookCopyDto
    {
        public Guid Id { get; set; }
        public Guid BookId { get; set; }
        public string? BookTitle { get; set; }
        public int CopyNumber { get; set; }
        public string Barcode { get; set; }
        public string QRCode { get; set; }
        public BookCopyStatus Status { get; set; }
        public string? Condition { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class CreateBookCopyDto
    {
        [Required(ErrorMessage = "Book ID is required")]
        public Guid BookId { get; set; }
        [StringLength(20, ErrorMessage = "Condition cannot exceed 20 characters")]
        public string? Condition { get; set; } = "Good";
        [StringLength(200, ErrorMessage = "Notes cannot exceed 200 characters")]
        public string? Notes { get; set; }
    }
    public class CreateMultipleBookCopiesDto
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
    public class UpdateBookCopyDto
    {
        [Required]
        public Guid Id { get; set; }
        public BookCopyStatus Status { get; set; }
        [StringLength(20, ErrorMessage = "Condition cannot exceed 20 characters")]
        public string? Condition { get; set; }
        [StringLength(200, ErrorMessage = "Notes cannot exceed 200 characters")]
        public string? Notes { get; set; }
    }
}
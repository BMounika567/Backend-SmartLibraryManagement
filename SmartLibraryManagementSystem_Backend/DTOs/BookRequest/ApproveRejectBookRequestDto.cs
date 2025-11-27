using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.DTOs.BookRequest
{
    public class ApproveRejectBookRequestDto
    {
        [StringLength(500, ErrorMessage = "Librarian notes cannot exceed 500 characters")]
        public string? LibrarianNotes { get; set; }
    }
}
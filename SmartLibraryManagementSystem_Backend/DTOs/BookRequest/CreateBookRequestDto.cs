using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.DTOs.BookRequest
{
    public class CreateBookRequestDto
    {
        [Required]
        public Guid BookId { get; set; }
    }
}
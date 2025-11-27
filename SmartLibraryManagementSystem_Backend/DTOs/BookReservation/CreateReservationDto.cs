using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.DTOs.BookReservation
{
    public class CreateReservationDto
    {
        [Required]
        public Guid BookId { get; set; }
    }
}
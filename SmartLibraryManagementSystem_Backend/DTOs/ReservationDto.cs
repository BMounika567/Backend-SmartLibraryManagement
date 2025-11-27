using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.DTOs
{
    public class CreateReservationDto
    {
        [Required]
        public Guid BookId { get; set; }
        [Required]
        public Guid MemberId { get; set; }
        public string? Notes { get; set; }
    }
    public class CancelReservationDto
    {
        public string? CancellationReason { get; set; }
    }
}
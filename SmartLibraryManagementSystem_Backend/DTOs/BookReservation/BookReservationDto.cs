using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.DTOs.BookReservation
{
    public class BookReservationDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? UserName { get; set; }
        public string? UserEmail { get; set; }
        public Guid BookId { get; set; }
        public string? BookTitle { get; set; }
        public string? BookAuthor { get; set; }
        public string? BookISBN { get; set; }
        public DateTime ReservedDate { get; set; }
        public DateTime? NotifiedDate { get; set; }
        public DateTime? PickupDeadline { get; set; }
        public DateTime? PickupDate { get; set; }
        public int Priority { get; set; }
        public string Status { get; set; } = "Pending";
        public string? LibrarianNotes { get; set; }
        public bool IsCompleted => Status == "Completed";
        public bool IsCancelled => Status == "Cancelled";
        public DateTime CreatedDate { get; set; }
    }
    public class CreateBookReservationDto
    {
        [Required(ErrorMessage = "User ID is required")]
        public Guid UserId { get; set; }
        [Required(ErrorMessage = "Book ID is required")]
        public Guid BookId { get; set; }
    }
    public class UpdateBookReservationDto
    {
        [Required]
        public Guid Id { get; set; }
        public DateTime? PickupDate { get; set; }
        public string? Status { get; set; }
    }
    public class CompleteReservationDto
    {
        [Required]
        public Guid ReservationId { get; set; }
        public DateTime? PickupDate { get; set; } = DateTime.UtcNow;
    }
    public class CancelReservationDto
    {
        [Required]
        public Guid ReservationId { get; set; }
        public string? LibrarianNotes { get; set; }
    }
    public class NotifyAvailableDto
    {
        public string? LibrarianNotes { get; set; }
    }
    public class AutoNotifyDto
    {
        [Required]
        public Guid BookId { get; set; }
    }
}
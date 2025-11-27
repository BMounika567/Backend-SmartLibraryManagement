using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.DTOs.BookRequest
{
    public class BookRequestDto
    {
        public string Id { get; set; }
        public string BookTitle { get; set; }
        public string BookAuthor { get; set; }
        public string StudentName { get; set; }
        public string StudentEmail { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public DateTime? PickupDeadline { get; set; }
        public DateTime? PickupDate { get; set; }
        public BookRequestStatus Status { get; set; }
        public string? LibrarianNotes { get; set; }
        public string? ApprovedByLibrarianName { get; set; }
        public bool BookAvailable { get; set; }
    }
    public class GetBookRequestDto
    {
        public string Id { get; set; }
    }
    public class ApproveBookRequestDto : ApproveRejectBookRequestDto
    {
        public string Id { get; set; }
    }
    public class RejectBookRequestDto : ApproveRejectBookRequestDto
    {
        public string Id { get; set; }
    }
    public class CompletePickupDto
    {
        public string Id { get; set; }
    }
    public class CancelBookRequestDto
    {
        public string Id { get; set; }
    }
}
namespace SmartLibraryManagementSystem_Backend.DTOs
{
    public class BookAvailabilityDto
    {
        public Guid BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public int IssuedCopies { get; set; }
        public bool IsAvailable { get; set; }
        public string Category { get; set; } = string.Empty;
        public DateTime? EstimatedReturnDate { get; set; }
        public List<BookCopyAvailabilityDto> Copies { get; set; } = new();
    }
    public class BookCopyAvailabilityDto
    {
        public Guid Id { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime? LastIssuedDate { get; set; }
        public DateTime? DueDate { get; set; }
    }
    public class AvailabilitySummaryDto
    {
        public int TotalBooks { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public int IssuedCopies { get; set; }
        public int BooksWithAvailableCopies { get; set; }
        public int BooksCompletelyIssued { get; set; }
        public double AvailabilityPercentage { get; set; }
    }
}
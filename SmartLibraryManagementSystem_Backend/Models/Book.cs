using System.ComponentModel.DataAnnotations;
using SmartLibraryManagementSystem_Backend.Models.Base;
namespace SmartLibraryManagementSystem_Backend.Models
{
    public class Book : TenantEntity
    {
        [Required, MaxLength(150)]
        public string Title { get; set; }
        [Required, MaxLength(100)]
        public string Author { get; set; }
        [MaxLength(20)]
        public string ISBN { get; set; }
        [MaxLength(500)]
        public string Description { get; set; }
        [Required]
        public Guid CategoryId { get; set; }
        [MaxLength(300)]
        public string CoverImageUrl { get; set; }
        public int PublishYear { get; set; }
        [Required]
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        [MaxLength(30)]
        public string ShelfNumber { get; set; }
        [MaxLength(50)]
        public string Section { get; set; }
        [MaxLength(10)]
        public string? Floor { get; set; }
        [MaxLength(20)]
        public string? Aisle { get; set; }
        [MaxLength(50)]
        public string? LocationNotes { get; set; }
        [MaxLength(100)]
        public string? Publisher { get; set; }
        [MaxLength(20)]
        public string? Edition { get; set; }
        [MaxLength(10)]
        public string? Language { get; set; } = "English";
        public int? PageCount { get; set; }
        public int IssueCount { get; set; } = 0;
        public DateTime? LastIssuedDate { get; set; }
        public bool IsActive { get; set; } = true;
        public BookCategory Category { get; set; }
        public ICollection<BookCopy> Copies { get; set; }= new List<BookCopy>();
        public ICollection<BookIssue> BookIssues { get; set; } = new List<BookIssue>();
        public ICollection<BookReservation> BookReservations { get; set; } = new List<BookReservation>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}

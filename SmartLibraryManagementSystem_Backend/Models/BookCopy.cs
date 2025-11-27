using System.ComponentModel.DataAnnotations;
using SmartLibraryManagementSystem_Backend.Models.Base;
namespace SmartLibraryManagementSystem_Backend.Models
{
    public enum BookCopyStatus { Available, Issued, Reserved, Lost, Maintenance }
    public class BookCopy : TenantEntity
    {
        [Required]
        public Guid BookId { get; set; }
        [Required]
        public int CopyNumber { get; set; }
        [MaxLength(100)]
        public string Barcode { get; set; }
        [MaxLength(200)]
        public string QRCode { get; set; }
        public BookCopyStatus Status { get; set; } = BookCopyStatus.Available;
        public DateTime? LastIssuedDate { get; set; }
        public DateTime? LastReturnedDate { get; set; }
        public int IssueCount { get; set; } = 0;
        [MaxLength(20)]
        public string Condition { get; set; } = "Good";
        [MaxLength(200)]
        public string? Notes { get; set; }
        [MaxLength(50)]
        public string? CurrentLocation { get; set; }
        public bool IsActive { get; set; } = true;
        public void GenerateCodes()
        {
            if (string.IsNullOrEmpty(Barcode))
            {
                Barcode = $"BC{BookId.ToString()[..8].ToUpper()}{CopyNumber:D3}";
            }
            if (string.IsNullOrEmpty(QRCode))
            {
                if (Id != Guid.Empty)
                {
                    QRCode = $"QR{Id.ToString()[..8].ToUpper()}";
                }
                else
                {
                    QRCode = $"QR{Guid.NewGuid().ToString()[..8].ToUpper()}";
                }
            }
        }
        public Book Book { get; set; }
    }
}

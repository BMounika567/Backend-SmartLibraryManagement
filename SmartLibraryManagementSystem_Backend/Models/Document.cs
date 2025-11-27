using System.ComponentModel.DataAnnotations;
using SmartLibraryManagementSystem_Backend.Models.Base;
namespace SmartLibraryManagementSystem_Backend.Models
{
    public class Document : TenantEntity
    {
        [Required, MaxLength(200)]
        public string Title { get; set; }
        [MaxLength(500)]
        public string? Description { get; set; }
        [Required, MaxLength(300)]
        public string FileUrl { get; set; }
        [MaxLength(50)]
        public string FileType { get; set; }
        public long FileSize { get; set; }
        [Required, MaxLength(50)]
        public string Category { get; set; }
        [Required]
        public Guid UploadedBy { get; set; }
        public virtual User User { get; set; }
    }
}
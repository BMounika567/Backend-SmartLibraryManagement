using System.ComponentModel.DataAnnotations;
using SmartLibraryManagementSystem_Backend.Models.Base;
namespace SmartLibraryManagementSystem_Backend.Models
{
    public class Review : TenantEntity
    {
        [Required]
        public Guid BookId { get; set; }
        public virtual Book Book { get; set; }
        [Required]
        public Guid UserId { get; set; }
        public virtual User User { get; set; }
        [Range(1, 5)]
        public int Rating { get; set; }
        [StringLength(500)]
        public string? Comment { get; set; }
    }
}

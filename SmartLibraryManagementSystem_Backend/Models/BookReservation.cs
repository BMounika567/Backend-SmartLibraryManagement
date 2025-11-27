using System.ComponentModel.DataAnnotations;
using SmartLibraryManagementSystem_Backend.Models.Base;
namespace SmartLibraryManagementSystem_Backend.Models
{
    public class BookReservation : TenantEntity
    {
        [Required]
        public Guid BookId { get; set; }
        public virtual Book Book { get; set; }
        [Required]
        public Guid UserId { get; set; }
        public virtual User User { get; set; }
        public DateTime ReservedDate { get; set; } = DateTime.UtcNow;
        public DateTime? NotifiedDate { get; set; }
        public DateTime? PickupDeadline { get; set; }
        public DateTime? PickupDate { get; set; }
        public int Priority { get; set; } = 1;
        [StringLength(20)]
        public string Status { get; set; } = "Pending";
        [StringLength(500)]
        public string? LibrarianNotes { get; set; }
    }
}

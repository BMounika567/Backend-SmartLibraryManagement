using System.ComponentModel.DataAnnotations;
using SmartLibraryManagementSystem_Backend.Models.Base;
namespace SmartLibraryManagementSystem_Backend.Models
{
    public class Library : BaseEntity
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, MaxLength(20)]
        public string Code { get; set; }
        [MaxLength(200)]
        public string Address { get; set; }
        [MaxLength(15)]
        public string Phone { get; set; }
        [MaxLength(300)]
        public string LogoUrl { get; set; }
        [MaxLength(300)]
        public string? BannerImageUrl { get; set; }
        [MaxLength(1000)]
        public string? InteriorImagesJson { get; set; }
        [MaxLength(300)]
        public string? FloorPlanImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<User> Users { get; set; }=new List<User>();
        public ICollection<BookCategory> Categories { get; set; } = new List<BookCategory>();
        public ICollection<Book> Books { get; set; } = new List<Book>();
        public LibrarySettings? Settings { get; set; }
    }
}

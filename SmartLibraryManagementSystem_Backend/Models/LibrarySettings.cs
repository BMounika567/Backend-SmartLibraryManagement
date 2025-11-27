using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SmartLibraryManagementSystem_Backend.Models.Base;
namespace SmartLibraryManagementSystem_Backend.Models
{
    public class LibrarySettings : TenantEntity
    {
        public int MaxBooksAllowed { get; set; } = 3;
        public int MaxDaysAllowed { get; set; } = 14;
        [Column(TypeName = "decimal(10,2)")]
        public decimal FinePerDay { get; set; } = 5;
        [Column(TypeName = "decimal(10,2)")]
        public decimal MembershipFee { get; set; } = 0;
    }
}

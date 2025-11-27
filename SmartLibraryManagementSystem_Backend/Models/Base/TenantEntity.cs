using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.Models.Base
{
    public class TenantEntity: BaseEntity
    {
        [Required]
        public Guid TenantId { get; set; }
    }
}

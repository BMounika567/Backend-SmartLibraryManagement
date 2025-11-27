namespace SmartLibraryManagementSystem_Backend.DTOs
{
    public class LibraryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string? EmailDomain { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? LogoUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int TotalUsers { get; set; }
        public int TotalBooks { get; set; }
    }
}

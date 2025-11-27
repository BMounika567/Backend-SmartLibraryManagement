namespace SmartLibraryManagementSystem_Backend.DTOs
{
    public class NotificationDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool IsEmailSent { get; set; }
        public DateTime? SentDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UserName { get; set; } = string.Empty;
    }
    public class CreateNotificationDto
    {
        public Guid UserId { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
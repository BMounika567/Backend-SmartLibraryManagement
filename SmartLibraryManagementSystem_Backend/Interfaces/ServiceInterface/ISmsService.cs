namespace SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface
{
    public interface ISmsService
    {
        Task<bool> SendSmsAsync(string phoneNumber, string message);
    }
}
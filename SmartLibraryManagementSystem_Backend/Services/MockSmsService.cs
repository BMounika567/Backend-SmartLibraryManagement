using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class MockSmsService : ISmsService
    {
        public async Task<bool> SendSmsAsync(string phoneNumber, string message)
        {
            await Task.Delay(500);
            return true;
        }
    }
}
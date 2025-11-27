using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class HybridSmsService : ISmsService
    {
        private readonly TwilioSmsService _twilioService;
        private readonly MockSmsService _mockService;
        private readonly IConfiguration _configuration;
        private readonly HashSet<string> _verifiedNumbers = new()
        {
            "+919392514991",
            "+919392448734"
        };
        public HybridSmsService(IConfiguration configuration)
        {
            _configuration = configuration;
            _twilioService = new TwilioSmsService(configuration);
            _mockService = new MockSmsService();
        }
        public async Task<bool> SendSmsAsync(string phoneNumber, string message)
        {
            if (_verifiedNumbers.Contains(phoneNumber))
            {
                return await _twilioService.SendSmsAsync(phoneNumber, message);
            }
            else
            {
                return await _mockService.SendSmsAsync(phoneNumber, message);
            }
        }
    }
}
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class TwilioSmsService : ISmsService
    {
        private readonly IConfiguration _configuration;
        public TwilioSmsService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task<bool> SendSmsAsync(string phoneNumber, string message)
        {
            try
            {
                var accountSid = _configuration["Twilio:AccountSid"];
                var authToken = _configuration["Twilio:AuthToken"];
                var fromNumber = _configuration["Twilio:FromNumber"];
                TwilioClient.Init(accountSid, authToken);
                var messageResource = await MessageResource.CreateAsync(
                    body: $"Smart Library: {message}",
                    from: new Twilio.Types.PhoneNumber(fromNumber),
                    to: new Twilio.Types.PhoneNumber(phoneNumber)
                );
                return messageResource.Status != MessageResource.StatusEnum.Failed;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
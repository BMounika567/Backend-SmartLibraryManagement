using SmartLibraryManagementSystem_Backend.Services;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class StartupReminderService : IHostedService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<StartupReminderService> _logger;
        public StartupReminderService(IServiceProvider serviceProvider, ILogger<StartupReminderService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting reminder service on application startup");
            _ = Task.Run(async () =>
            {
                await Task.Delay(5000, cancellationToken);
                using var scope = _serviceProvider.CreateScope();
                var reminderService = scope.ServiceProvider.GetRequiredService<BookReminderService>();
                await reminderService.CheckAndSendRemindersAsync();
            }, cancellationToken);
        }
        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Stopping reminder service");
            return Task.CompletedTask;
        }
    }
}
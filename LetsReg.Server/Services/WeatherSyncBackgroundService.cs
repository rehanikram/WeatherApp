using Microsoft.Extensions.Options;

namespace LetsReg.Server.Services
{
    public class WeatherSyncBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<WeatherSyncBackgroundService> _logger;
        private readonly OpenWeatherSettings _settings;

        public WeatherSyncBackgroundService(
            IServiceProvider serviceProvider,
            ILogger<WeatherSyncBackgroundService> logger,
            IOptions<OpenWeatherSettings> settings)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _settings = settings.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Weather Sync Background Service is starting.");

            // Initial sync on startup
            await PerformSyncAsync();

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(TimeSpan.FromMinutes(_settings.UpdateIntervalMinutes), stoppingToken);
                    await PerformSyncAsync();
                }
                catch (OperationCanceledException)
                {
                    _logger.LogInformation("Weather Sync Background Service is stopping.");
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred in Weather Sync Background Service.");
                }
            }
        }

        private async Task PerformSyncAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var weatherService = scope.ServiceProvider.GetRequiredService<IWeatherService>();
            
            try
            {
                await weatherService.SyncWeatherDataAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to sync weather data");
            }
        }

        public override async Task StopAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Weather Sync Background Service is stopping.");
            await base.StopAsync(stoppingToken);
        }
    }
}

using LetsReg.Server.Services;

namespace LetsReg.Server.BackgroundServices
{
    public class CitySyncBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<CitySyncBackgroundService> _logger;
        private readonly TimeSpan _syncInterval = TimeSpan.FromDays(7); // Sync every 7 days
        private readonly TimeSpan _initialDelay = TimeSpan.FromSeconds(30); // Wait 30 seconds on startup

        public CitySyncBackgroundService(
            IServiceProvider serviceProvider,
            ILogger<CitySyncBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("City Sync Background Service is starting.");

            // Wait a bit before starting to let the app fully initialize
            await Task.Delay(_initialDelay, stoppingToken);

            // Check if initial sync is needed
            using (var scope = _serviceProvider.CreateScope())
            {
                var cityService = scope.ServiceProvider.GetRequiredService<ICityService>();
                var cityCount = await cityService.GetCityCountAsync();

                if (cityCount == 0)
                {
                    _logger.LogInformation("No cities in database. Performing initial sync...");
                    await cityService.SyncCitiesFromOpenWeatherAsync();
                }
                else
                {
                    _logger.LogInformation($"Database already contains {cityCount} cities. Skipping initial sync.");
                }
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _logger.LogInformation("City sync interval reached. Starting sync...");

                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var cityService = scope.ServiceProvider.GetRequiredService<ICityService>();
                        await cityService.SyncCitiesFromOpenWeatherAsync();
                    }

                    _logger.LogInformation($"City sync completed. Next sync in {_syncInterval.TotalDays} days.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred during city sync.");
                }

                // Wait for the next sync interval
                await Task.Delay(_syncInterval, stoppingToken);
            }

            _logger.LogInformation("City Sync Background Service is stopping.");
        }
    }
}

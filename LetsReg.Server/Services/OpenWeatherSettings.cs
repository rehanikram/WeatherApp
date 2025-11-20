namespace LetsReg.Server.Services
{
    public class OpenWeatherSettings
    {
        public string ApiKey { get; set; } = "2957a0e9273ed110c9091da1a2048c42";
        public string BaseUrl { get; set; } = "https://api.openweathermap.org/data/2.5";
        public int UpdateIntervalMinutes { get; set; } = 10; // Sync every 10 minutes
        public int MaxCitiesToSync { get; set; } = 200; // Limit cities to sync in one batch
    }
}

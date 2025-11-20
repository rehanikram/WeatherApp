using LetsReg.Server.Models;
using LetsReg.Server.Models.OpenWeather;
using LetsReg.Server.Repositories;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace LetsReg.Server.Services
{
    public interface IWeatherService
    {
        Task<List<WeatherData>> GetAllWeatherDataAsync();
        Task<(List<WeatherData> data, int totalCount)> GetFilteredWeatherDataAsync(WeatherQueryParameters queryParams);
        Task<WeatherData?> GetWeatherByCityAsync(string cityName);
        Task<WeatherData?> GetWeatherByIdAsync(int id);
        Task SyncWeatherDataAsync();
    }

    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly IWeatherRepository _weatherRepository;
        private readonly ICityRepository _cityRepository;
        private readonly OpenWeatherSettings _settings;
        private readonly ILogger<WeatherService> _logger;

        public WeatherService(
            HttpClient httpClient,
            IWeatherRepository weatherRepository,
            ICityRepository cityRepository,
            IOptions<OpenWeatherSettings> settings,
            ILogger<WeatherService> logger)
        {
            _httpClient = httpClient;
            _weatherRepository = weatherRepository;
            _cityRepository = cityRepository;
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task<List<WeatherData>> GetAllWeatherDataAsync()
        {
            return await _weatherRepository.GetAllAsync();
        }

        public async Task<(List<WeatherData> data, int totalCount)> GetFilteredWeatherDataAsync(WeatherQueryParameters queryParams)
        {
            var allData = await _weatherRepository.GetAllAsync();
            var query = allData.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(queryParams.SearchTerm))
            {
                var searchTerm = queryParams.SearchTerm.ToLower();
                query = query.Where(w => 
                    w.CityName.ToLower().Contains(searchTerm) ||
                    w.WeatherDescription.ToLower().Contains(searchTerm) ||
                    w.WeatherMain.ToLower().Contains(searchTerm));
            }

            // Apply temperature filters
            if (queryParams.MinTemperature.HasValue)
            {
                query = query.Where(w => w.Temperature >= queryParams.MinTemperature.Value);
            }

            if (queryParams.MaxTemperature.HasValue)
            {
                query = query.Where(w => w.Temperature <= queryParams.MaxTemperature.Value);
            }

            // Apply sorting
            query = queryParams.SortBy?.ToLower() switch
            {
                "temperature" => queryParams.SortOrder?.ToLower() == "desc" 
                    ? query.OrderByDescending(w => w.Temperature)
                    : query.OrderBy(w => w.Temperature),
                "lastupdated" => queryParams.SortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(w => w.LastUpdated)
                    : query.OrderBy(w => w.LastUpdated),
                "humidity" => queryParams.SortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(w => w.Humidity)
                    : query.OrderBy(w => w.Humidity),
                _ => queryParams.SortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(w => w.CityName)
                    : query.OrderBy(w => w.CityName)
            };

            var totalCount = query.Count();

            // Apply pagination
            var paginatedData = query
                .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
                .Take(queryParams.PageSize)
                .ToList();

            return (paginatedData, totalCount);
        }

        public async Task<WeatherData?> GetWeatherByCityAsync(string cityName)
        {
            return await _weatherRepository.GetByCityNameAsync(cityName);
        }

        public async Task<WeatherData?> GetWeatherByIdAsync(int id)
        {
            var allData = await _weatherRepository.GetAllAsync();
            return allData.FirstOrDefault(w => w.Id == id);
        }

        public async Task SyncWeatherDataAsync()
        {
            _logger.LogInformation("Starting weather data synchronization from database cities...");

            // Get active cities from database
            var cities = await _cityRepository.GetActiveAsync();
            
            if (cities == null || cities.Count == 0)
            {
                _logger.LogWarning("No active cities found in database. Skipping weather sync.");
                return;
            }

            // Limit the number of cities to sync (to avoid API rate limits)
            var citiesToSync = cities
                .OrderBy(c => c.Name)
                .Take(_settings.MaxCitiesToSync)
                .ToList();

            _logger.LogInformation($"Syncing weather data for {citiesToSync.Count} cities from database...");

            int successCount = 0;
            int failCount = 0;

            foreach (var city in citiesToSync)
            {
                try
                {
                    var weatherData = await FetchWeatherFromApiAsync(city);
                    if (weatherData != null)
                    {
                        await UpsertWeatherDataAsync(weatherData);
                        successCount++;
                        _logger.LogDebug($"Successfully synced weather data for {city.Name}, {city.Country}");
                    }
                    else
                    {
                        failCount++;
                    }

                    // Small delay to avoid hitting API rate limits
                    await Task.Delay(100);
                }
                catch (Exception ex)
                {
                    failCount++;
                    _logger.LogError(ex, $"Error syncing weather data for {city.Name}, {city.Country}");
                }
            }

            _logger.LogInformation($"Weather data synchronization completed. Success: {successCount}, Failed: {failCount}");
        }

        private async Task<WeatherData?> FetchWeatherFromApiAsync(City city)
        {
            try
            {
                // Use lat/lon for more accurate results
                var url = $"{_settings.BaseUrl}/weather?lat={city.Latitude}&lon={city.Longitude}&appid={_settings.ApiKey}&units=metric";
                
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning($"Failed to fetch weather for {city.Name}, {city.Country}. Status: {response.StatusCode}");
                    return null;
                }

                var jsonContent = await response.Content.ReadAsStringAsync();
                var openWeatherResponse = JsonSerializer.Deserialize<OpenWeatherResponse>(jsonContent);

                if (openWeatherResponse == null)
                {
                    _logger.LogWarning($"Failed to deserialize weather data for {city.Name}, {city.Country}");
                    return null;
                }

                return MapToWeatherData(openWeatherResponse, city);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching weather data for {city.Name}, {city.Country}");
                return null;
            }
        }

        private WeatherData MapToWeatherData(OpenWeatherResponse response, City city)
        {
            var weather = response.Weather?.FirstOrDefault();
            var dateTime = DateTimeOffset.FromUnixTimeSeconds(response.Dt).DateTime;

            return new WeatherData
            {
                CityName = city.Name, // Use city name from database for consistency
                Latitude = city.Latitude,
                Longitude = city.Longitude,
                Temperature = response.Main?.Temp ?? 0,
                FeelsLike = response.Main?.FeelsLike ?? 0,
                TempMin = response.Main?.TempMin ?? 0,
                TempMax = response.Main?.TempMax ?? 0,
                Pressure = response.Main?.Pressure ?? 0,
                Humidity = response.Main?.Humidity ?? 0,
                WeatherMain = weather?.Main ?? string.Empty,
                WeatherDescription = weather?.Description ?? string.Empty,
                WindSpeed = response.Wind?.Speed ?? 0,
                WindDeg = response.Wind?.Deg ?? 0,
                Cloudiness = response.Clouds?.All ?? 0,
                DateTime = dateTime,
                LastUpdated = DateTime.UtcNow,
                ApiId = city.ApiId.ToString() // Use city's API ID
            };
        }

        private async Task UpsertWeatherDataAsync(WeatherData weatherData)
        {
            var existingData = await _weatherRepository.GetByApiIdAsync(weatherData.ApiId);

            if (existingData != null)
            {
                // Update existing record
                existingData.Temperature = weatherData.Temperature;
                existingData.FeelsLike = weatherData.FeelsLike;
                existingData.TempMin = weatherData.TempMin;
                existingData.TempMax = weatherData.TempMax;
                existingData.Pressure = weatherData.Pressure;
                existingData.Humidity = weatherData.Humidity;
                existingData.WeatherMain = weatherData.WeatherMain;
                existingData.WeatherDescription = weatherData.WeatherDescription;
                existingData.WindSpeed = weatherData.WindSpeed;
                existingData.WindDeg = weatherData.WindDeg;
                existingData.Cloudiness = weatherData.Cloudiness;
                existingData.DateTime = weatherData.DateTime;
                existingData.LastUpdated = weatherData.LastUpdated;

                await _weatherRepository.UpdateAsync(existingData);
            }
            else
            {
                // Add new record
                await _weatherRepository.AddAsync(weatherData);
            }

            await _weatherRepository.SaveChangesAsync();
        }
    }
}

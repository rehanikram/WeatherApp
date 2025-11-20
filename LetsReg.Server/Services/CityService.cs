using LetsReg.Server.Models;
using LetsReg.Server.Models.OpenWeather;
using LetsReg.Server.Repositories;
using System.IO.Compression;
using System.Text.Json;

namespace LetsReg.Server.Services
{
    public interface ICityService
    {
        Task<List<City>> GetAllCitiesAsync();
        Task<List<City>> GetActiveCitiesAsync();
        Task<List<City>> SearchCitiesAsync(string searchTerm, int limit = 50);
        Task<City?> GetCityByIdAsync(int id);
        Task<bool> SyncCitiesFromOpenWeatherAsync();
        Task<int> GetCityCountAsync();
    }

    public class CityService : ICityService
    {
        private readonly ICityRepository _cityRepository;
        private readonly HttpClient _httpClient;
        private readonly ILogger<CityService> _logger;
        private const string CITY_LIST_URL = "http://bulk.openweathermap.org/sample/city.list.json.gz";

        public CityService(
            ICityRepository cityRepository,
            HttpClient httpClient,
            ILogger<CityService> logger)
        {
            _cityRepository = cityRepository;
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<List<City>> GetAllCitiesAsync()
        {
            return await _cityRepository.GetAllAsync();
        }

        public async Task<List<City>> GetActiveCitiesAsync()
        {
            return await _cityRepository.GetActiveAsync();
        }

        public async Task<List<City>> SearchCitiesAsync(string searchTerm, int limit = 50)
        {
            return await _cityRepository.SearchByNameAsync(searchTerm, limit);
        }

        public async Task<City?> GetCityByIdAsync(int id)
        {
            return await _cityRepository.GetByIdAsync(id);
        }

        public async Task<int> GetCityCountAsync()
        {
            return await _cityRepository.GetCountAsync();
        }

        public static string CleanCityList(string jsonInput)
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var jsonOutputList = new List<OpenWeatherCityDto>();

            using var doc = JsonDocument.Parse(jsonInput);
            int index = 0;

            foreach (var element in doc.RootElement.EnumerateArray())
            {
                try
                {
                    var city = element.Deserialize<OpenWeatherCityDto>(options);
                    if (city != null)
                        jsonOutputList.Add(city);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Skipped index {index}: {ex.Message}");
                }
                index++;
            }

            return JsonSerializer.Serialize(jsonOutputList, new JsonSerializerOptions { WriteIndented = true });
        }



        public async Task<bool> SyncCitiesFromOpenWeatherAsync()
        {
            try
            {
                _logger.LogInformation("Starting city list sync from OpenWeatherMap...");

                // Download the gzipped JSON file
                var response = await _httpClient.GetAsync(CITY_LIST_URL);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"Failed to download city list. Status: {response.StatusCode}");
                    return false;
                }

                // Decompress and read the JSON
                await using var stream = await response.Content.ReadAsStreamAsync();
                await using var decompressedStream = new GZipStream(stream, CompressionMode.Decompress);
                using var reader = new StreamReader(decompressedStream);
                var json = await reader.ReadToEndAsync();
                var cleanedJson = CleanCityList(json);
                // Deserialize the city list with proper options
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
                };

                var openWeatherCities = JsonSerializer.Deserialize<List<OpenWeatherCityDto>>(cleanedJson, options);

                if (openWeatherCities == null || openWeatherCities.Count == 0)
                {
                    _logger.LogWarning("No cities found in the downloaded file.");
                    return false;
                }

                _logger.LogInformation($"Downloaded {openWeatherCities.Count} cities from OpenWeatherMap.");

                // Process cities in batches to avoid memory issues
                const int batchSize = 1000;
                int totalProcessed = 0;
                int totalAdded = 0;
                int totalUpdated = 0;

                for (int i = 0; i < openWeatherCities.Count; i += batchSize)
                {
                    var batch = openWeatherCities.Skip(i).Take(batchSize).ToList();
                    
                    foreach (var owCity in batch)
                    {
                        try
                        {
                            var existingCity = await _cityRepository.GetByApiIdAsync(owCity.Id);

                            if (existingCity == null)
                            {
                                // Add new city
                                var newCity = new City
                                {
                                    ApiId = owCity.Id,
                                    Name = owCity.Name,
                                    State = owCity.State,
                                    Country = owCity.Country,
                                    Latitude = owCity.Coord?.Lat ?? 0,
                                    Longitude = owCity.Coord?.Lon ?? 0,
                                    IsActive = true,
                                    CreatedAt = DateTime.UtcNow,
                                    LastUpdated = DateTime.UtcNow
                                };

                                await _cityRepository.AddAsync(newCity);
                                totalAdded++;
                            }
                            else
                            {
                                // Update existing city if data changed
                                bool hasChanges = false;

                                if (existingCity.Name != owCity.Name)
                                {
                                    existingCity.Name = owCity.Name;
                                    hasChanges = true;
                                }

                                if (existingCity.State != owCity.State)
                                {
                                    existingCity.State = owCity.State;
                                    hasChanges = true;
                                }

                                if (existingCity.Country != owCity.Country)
                                {
                                    existingCity.Country = owCity.Country;
                                    hasChanges = true;
                                }

                                if (owCity.Coord != null)
                                {
                                    if (Math.Abs(existingCity.Latitude - owCity.Coord.Lat) > 0.0001)
                                    {
                                        existingCity.Latitude = owCity.Coord.Lat;
                                        hasChanges = true;
                                    }

                                    if (Math.Abs(existingCity.Longitude - owCity.Coord.Lon) > 0.0001)
                                    {
                                        existingCity.Longitude = owCity.Coord.Lon;
                                        hasChanges = true;
                                    }
                                }

                                if (hasChanges)
                                {
                                    await _cityRepository.UpdateAsync(existingCity);
                                    totalUpdated++;
                                }
                            }

                            totalProcessed++;
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, $"Error processing city {owCity.Name} (ID: {owCity.Id})");
                        }
                    }

                    // Save batch changes
                    await _cityRepository.SaveChangesAsync();
                    _logger.LogInformation($"Processed batch {i / batchSize + 1}: {totalProcessed}/{openWeatherCities.Count} cities");
                }

                _logger.LogInformation($"City sync completed. Total: {totalProcessed}, Added: {totalAdded}, Updated: {totalUpdated}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing cities from OpenWeatherMap");
                return false;
            }
        }
    }
}

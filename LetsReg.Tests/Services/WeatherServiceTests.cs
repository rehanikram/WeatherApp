using LetsReg.Server.Models;
using LetsReg.Server.Models.OpenWeather;
using LetsReg.Server.Repositories;
using LetsReg.Server.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using FluentAssertions;

namespace LetsReg.Tests.Services
{
    public class WeatherServiceTests
    {
        private readonly Mock<IWeatherRepository> _weatherRepositoryMock;
        private readonly Mock<ICityRepository> _cityRepositoryMock;
        private readonly Mock<HttpMessageHandler> _httpMessageHandlerMock;
        private readonly Mock<ILogger<WeatherService>> _loggerMock;
        private readonly HttpClient _httpClient;
        private readonly OpenWeatherSettings _settings;
        private readonly WeatherService _weatherService;

        public WeatherServiceTests()
        {
            _weatherRepositoryMock = new Mock<IWeatherRepository>();
            _cityRepositoryMock = new Mock<ICityRepository>();
            _httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            _loggerMock = new Mock<ILogger<WeatherService>>();
            
            _httpClient = new HttpClient(_httpMessageHandlerMock.Object);
            
            _settings = new OpenWeatherSettings
            {
                ApiKey = "test-api-key",
                BaseUrl = "https://api.openweathermap.org/data/2.5",
                UpdateIntervalMinutes = 10,
                MaxCitiesToSync = 200
            };

            var options = Options.Create(_settings);

            _weatherService = new WeatherService(
                _httpClient,
                _weatherRepositoryMock.Object,
                _cityRepositoryMock.Object,
                options,
                _loggerMock.Object
            );
        }

        [Fact]
        public async Task GetAllWeatherDataAsync_ShouldReturnAllWeatherData()
        {
            // Arrange
            var expectedData = new List<WeatherData>
            {
                new WeatherData { Id = 1, CityName = "London", Temperature = 15.5 },
                new WeatherData { Id = 2, CityName = "Paris", Temperature = 18.2 }
            };

            _weatherRepositoryMock
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(expectedData);

            // Act
            var result = await _weatherService.GetAllWeatherDataAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.Should().BeEquivalentTo(expectedData);
            _weatherRepositoryMock.Verify(repo => repo.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetWeatherByCityAsync_ShouldReturnWeatherForSpecificCity()
        {
            // Arrange
            var cityName = "London";
            var expectedWeather = new WeatherData 
            { 
                Id = 1, 
                CityName = cityName, 
                Temperature = 15.5,
                WeatherDescription = "Cloudy"
            };

            _weatherRepositoryMock
                .Setup(repo => repo.GetByCityNameAsync(cityName))
                .ReturnsAsync(expectedWeather);

            // Act
            var result = await _weatherService.GetWeatherByCityAsync(cityName);

            // Assert
            result.Should().NotBeNull();
            result!.CityName.Should().Be(cityName);
            result.Temperature.Should().Be(15.5);
            _weatherRepositoryMock.Verify(repo => repo.GetByCityNameAsync(cityName), Times.Once);
        }

        [Fact]
        public async Task GetWeatherByCityAsync_WhenCityNotFound_ShouldReturnNull()
        {
            // Arrange
            var cityName = "NonExistentCity";
            
            _weatherRepositoryMock
                .Setup(repo => repo.GetByCityNameAsync(cityName))
                .ReturnsAsync((WeatherData?)null);

            // Act
            var result = await _weatherService.GetWeatherByCityAsync(cityName);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetFilteredWeatherDataAsync_ShouldApplySearchFilter()
        {
            // Arrange
            var allData = new List<WeatherData>
            {
                new WeatherData { Id = 1, CityName = "London", Temperature = 15.5, WeatherDescription = "Cloudy" },
                new WeatherData { Id = 2, CityName = "Paris", Temperature = 18.2, WeatherDescription = "Sunny" },
                new WeatherData { Id = 3, CityName = "Berlin", Temperature = 12.0, WeatherDescription = "Rainy" }
            };

            _weatherRepositoryMock
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(allData);

            var queryParams = new WeatherQueryParameters
            {
                SearchTerm = "lon",
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = await _weatherService.GetFilteredWeatherDataAsync(queryParams);

            // Assert
            result.data.Should().HaveCount(1);
            result.data.First().CityName.Should().Be("London");
            result.totalCount.Should().Be(1);
        }

        [Fact]
        public async Task GetFilteredWeatherDataAsync_ShouldApplyTemperatureFilters()
        {
            // Arrange
            var allData = new List<WeatherData>
            {
                new WeatherData { Id = 1, CityName = "London", Temperature = 15.5 },
                new WeatherData { Id = 2, CityName = "Paris", Temperature = 18.2 },
                new WeatherData { Id = 3, CityName = "Berlin", Temperature = 12.0 }
            };

            _weatherRepositoryMock
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(allData);

            var queryParams = new WeatherQueryParameters
            {
                MinTemperature = 15.0,
                MaxTemperature = 20.0,
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = await _weatherService.GetFilteredWeatherDataAsync(queryParams);

            // Assert
            result.data.Should().HaveCount(2);
            result.data.Should().AllSatisfy(w => 
            {
                w.Temperature.Should().BeGreaterThanOrEqualTo(15.0);
                w.Temperature.Should().BeLessThanOrEqualTo(20.0);
            });
        }

        [Fact]
        public async Task GetFilteredWeatherDataAsync_ShouldApplySorting()
        {
            // Arrange
            var allData = new List<WeatherData>
            {
                new WeatherData { Id = 1, CityName = "Paris", Temperature = 18.2 },
                new WeatherData { Id = 2, CityName = "London", Temperature = 15.5 },
                new WeatherData { Id = 3, CityName = "Berlin", Temperature = 12.0 }
            };

            _weatherRepositoryMock
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(allData);

            var queryParams = new WeatherQueryParameters
            {
                SortBy = "Temperature",
                SortOrder = "desc",
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = await _weatherService.GetFilteredWeatherDataAsync(queryParams);

            // Assert
            result.data.Should().HaveCount(3);
            result.data.First().Temperature.Should().Be(18.2);
            result.data.Last().Temperature.Should().Be(12.0);
        }

        [Fact]
        public async Task GetFilteredWeatherDataAsync_ShouldApplyPagination()
        {
            // Arrange
            var allData = Enumerable.Range(1, 50)
                .Select(i => new WeatherData 
                { 
                    Id = i, 
                    CityName = $"City{i:D2}", // Format as City01, City02, etc. for proper sorting
                    Temperature = 15.0 
                })
                .ToList();

            _weatherRepositoryMock
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(allData);

            var queryParams = new WeatherQueryParameters
            {
                PageNumber = 2,
                PageSize = 20
            };

            // Act
            var result = await _weatherService.GetFilteredWeatherDataAsync(queryParams);

            // Assert
            result.data.Should().HaveCount(20);
            result.totalCount.Should().Be(50);
            result.data.First().CityName.Should().Be("City21");
        }

        [Fact]
        public async Task SyncWeatherDataAsync_WhenNoCities_ShouldLogWarningAndReturn()
        {
            // Arrange
            _cityRepositoryMock
                .Setup(repo => repo.GetActiveAsync())
                .ReturnsAsync(new List<City>());

            // Act
            await _weatherService.SyncWeatherDataAsync();

            // Assert
            _weatherRepositoryMock.Verify(repo => repo.AddAsync(It.IsAny<WeatherData>()), Times.Never);
            _weatherRepositoryMock.Verify(repo => repo.UpdateAsync(It.IsAny<WeatherData>()), Times.Never);
        }

        [Fact]
        public async Task GetWeatherByIdAsync_ShouldReturnCorrectWeather()
        {
            // Arrange
            var weatherId = 1;
            var allData = new List<WeatherData>
            {
                new WeatherData { Id = 1, CityName = "London", Temperature = 15.5 },
                new WeatherData { Id = 2, CityName = "Paris", Temperature = 18.2 }
            };

            _weatherRepositoryMock
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(allData);

            // Act
            var result = await _weatherService.GetWeatherByIdAsync(weatherId);

            // Assert
            result.Should().NotBeNull();
            result!.Id.Should().Be(weatherId);
            result.CityName.Should().Be("London");
        }
    }
}

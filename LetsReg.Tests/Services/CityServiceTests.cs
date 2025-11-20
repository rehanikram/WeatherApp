using LetsReg.Server.Models;
using LetsReg.Server.Models.OpenWeather;
using LetsReg.Server.Repositories;
using LetsReg.Server.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using System.IO.Compression;
using System.Net;
using System.Text;
using System.Text.Json;
using FluentAssertions;

namespace LetsReg.Tests.Services
{
    public class CityServiceTests
    {
        private readonly Mock<ICityRepository> _cityRepositoryMock;
        private readonly Mock<HttpMessageHandler> _httpMessageHandlerMock;
        private readonly Mock<ILogger<CityService>> _loggerMock;
        private readonly HttpClient _httpClient;
        private readonly CityService _cityService;

        public CityServiceTests()
        {
            _cityRepositoryMock = new Mock<ICityRepository>();
            _httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            _loggerMock = new Mock<ILogger<CityService>>();
            
            _httpClient = new HttpClient(_httpMessageHandlerMock.Object);

            _cityService = new CityService(
                _cityRepositoryMock.Object,
                _httpClient,
                _loggerMock.Object
            );
        }

        [Fact]
        public async Task GetAllCitiesAsync_ShouldReturnAllCities()
        {
            // Arrange
            var expectedCities = new List<City>
            {
                new City { Id = 1, Name = "London", Country = "GB", IsActive = true },
                new City { Id = 2, Name = "Paris", Country = "FR", IsActive = true }
            };

            _cityRepositoryMock
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(expectedCities);

            // Act
            var result = await _cityService.GetAllCitiesAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.Should().BeEquivalentTo(expectedCities);
            _cityRepositoryMock.Verify(repo => repo.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetActiveCitiesAsync_ShouldReturnOnlyActiveCities()
        {
            // Arrange
            var expectedCities = new List<City>
            {
                new City { Id = 1, Name = "London", Country = "GB", IsActive = true },
                new City { Id = 2, Name = "Paris", Country = "FR", IsActive = true }
            };

            _cityRepositoryMock
                .Setup(repo => repo.GetActiveAsync())
                .ReturnsAsync(expectedCities);

            // Act
            var result = await _cityService.GetActiveCitiesAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.Should().AllSatisfy(c => c.IsActive.Should().BeTrue());
            _cityRepositoryMock.Verify(repo => repo.GetActiveAsync(), Times.Once);
        }

        [Fact]
        public async Task SearchCitiesAsync_ShouldReturnMatchingCities()
        {
            // Arrange
            var searchTerm = "lon";
            var expectedCities = new List<City>
            {
                new City { Id = 1, Name = "London", Country = "GB", IsActive = true }
            };

            _cityRepositoryMock
                .Setup(repo => repo.SearchByNameAsync(searchTerm, 50))
                .ReturnsAsync(expectedCities);

            // Act
            var result = await _cityService.SearchCitiesAsync(searchTerm);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(1);
            result.First().Name.Should().Be("London");
            _cityRepositoryMock.Verify(
                repo => repo.SearchByNameAsync(searchTerm, 50), 
                Times.Once
            );
        }

        [Fact]
        public async Task SearchCitiesAsync_WithCustomLimit_ShouldRespectLimit()
        {
            // Arrange
            var searchTerm = "city";
            var limit = 10;
            var expectedCities = Enumerable.Range(1, 10)
                .Select(i => new City { Id = i, Name = $"City{i}", Country = "US", IsActive = true })
                .ToList();

            _cityRepositoryMock
                .Setup(repo => repo.SearchByNameAsync(searchTerm, limit))
                .ReturnsAsync(expectedCities);

            // Act
            var result = await _cityService.SearchCitiesAsync(searchTerm, limit);

            // Assert
            result.Should().HaveCount(10);
            _cityRepositoryMock.Verify(
                repo => repo.SearchByNameAsync(searchTerm, limit), 
                Times.Once
            );
        }

        [Fact]
        public async Task GetCityByIdAsync_ShouldReturnCorrectCity()
        {
            // Arrange
            var cityId = 1;
            var expectedCity = new City 
            { 
                Id = cityId, 
                Name = "London", 
                Country = "GB", 
                IsActive = true 
            };

            _cityRepositoryMock
                .Setup(repo => repo.GetByIdAsync(cityId))
                .ReturnsAsync(expectedCity);

            // Act
            var result = await _cityService.GetCityByIdAsync(cityId);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(cityId);
            result.Name.Should().Be("London");
            _cityRepositoryMock.Verify(repo => repo.GetByIdAsync(cityId), Times.Once);
        }

        [Fact]
        public async Task GetCityByIdAsync_WhenNotFound_ShouldReturnNull()
        {
            // Arrange
            var cityId = 999;

            _cityRepositoryMock
                .Setup(repo => repo.GetByIdAsync(cityId))
                .ReturnsAsync((City)null);

            // Act
            var result = await _cityService.GetCityByIdAsync(cityId);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetCityCountAsync_ShouldReturnCorrectCount()
        {
            // Arrange
            var expectedCount = 100;

            _cityRepositoryMock
                .Setup(repo => repo.GetCountAsync())
                .ReturnsAsync(expectedCount);

            // Act
            var result = await _cityService.GetCityCountAsync();

            // Assert
            result.Should().Be(expectedCount);
            _cityRepositoryMock.Verify(repo => repo.GetCountAsync(), Times.Once);
        }

        [Fact]
        public async Task SyncCitiesFromOpenWeatherAsync_WhenDownloadFails_ShouldReturnFalse()
        {
            // Arrange
            _httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.InternalServerError
                });

            // Act
            var result = await _cityService.SyncCitiesFromOpenWeatherAsync();

            // Assert
            result.Should().BeFalse();
            _cityRepositoryMock.Verify(
                repo => repo.AddAsync(It.IsAny<City>()), 
                Times.Never
            );
        }

        [Fact]
        public async Task SyncCitiesFromOpenWeatherAsync_WithValidData_ShouldAddNewCities()
        {
            // Arrange
            var openWeatherCities = new List<OpenWeatherCityDto>
            {
                new OpenWeatherCityDto 
                { 
                    Id = 123, 
                    Name = "London", 
                    Country = "GB",
                    Coord = new CityCoordinates { Lat = 51.5074, Lon = -0.1278 }
                },
                new OpenWeatherCityDto 
                { 
                    Id = 456, 
                    Name = "Paris", 
                    Country = "FR",
                    Coord = new CityCoordinates { Lat = 48.8566, Lon = 2.3522 }
                }
            };

            var json = JsonSerializer.Serialize(openWeatherCities);
            var compressedData = CompressString(json);

            _httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StreamContent(new MemoryStream(compressedData))
                });

            _cityRepositoryMock
                .Setup(repo => repo.GetByApiIdAsync(It.IsAny<long>()))
                .ReturnsAsync((City)null);

            // Act
            var result = await _cityService.SyncCitiesFromOpenWeatherAsync();

            // Assert
            result.Should().BeTrue();
            _cityRepositoryMock.Verify(
                repo => repo.AddAsync(It.IsAny<City>()), 
                Times.Exactly(2)
            );
            _cityRepositoryMock.Verify(repo => repo.SaveChangesAsync(), Times.AtLeastOnce);
        }

        [Fact]
        public async Task SyncCitiesFromOpenWeatherAsync_WithExistingCities_ShouldUpdateChangedData()
        {
            // Arrange
            var openWeatherCities = new List<OpenWeatherCityDto>
            {
                new OpenWeatherCityDto 
                { 
                    Id = 123, 
                    Name = "London Updated", 
                    Country = "GB",
                    Coord = new CityCoordinates { Lat = 51.5074, Lon = -0.1278 }
                }
            };

            var json = JsonSerializer.Serialize(openWeatherCities);
            var compressedData = CompressString(json);

            _httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StreamContent(new MemoryStream(compressedData))
                });

            var existingCity = new City
            {
                Id = 1,
                ApiId = 123,
                Name = "London",
                Country = "GB",
                Latitude = 51.5074,
                Longitude = -0.1278
            };

            _cityRepositoryMock
                .Setup(repo => repo.GetByApiIdAsync(123))
                .ReturnsAsync(existingCity);

            // Act
            var result = await _cityService.SyncCitiesFromOpenWeatherAsync();

            // Assert
            result.Should().BeTrue();
            _cityRepositoryMock.Verify(
                repo => repo.UpdateAsync(It.Is<City>(c => c.Name == "London Updated")), 
                Times.Once
            );
        }

        private static byte[] CompressString(string text)
        {
            var bytes = Encoding.UTF8.GetBytes(text);
            using var output = new MemoryStream();
            using (var gzip = new GZipStream(output, CompressionMode.Compress))
            {
                gzip.Write(bytes, 0, bytes.Length);
            }
            return output.ToArray();
        }
    }
}

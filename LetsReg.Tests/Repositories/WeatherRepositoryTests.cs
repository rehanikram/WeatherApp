using LetsReg.Server.Data;
using LetsReg.Server.Models;
using LetsReg.Server.Repositories;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;

namespace LetsReg.Tests.Repositories
{
    public class WeatherRepositoryTests : IDisposable
    {
        private readonly WeatherDbContext _context;
        private readonly WeatherRepository _repository;

        public WeatherRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<WeatherDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new WeatherDbContext(options);
            _repository = new WeatherRepository(_context);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllWeatherData()
        {
            // Arrange
            var weatherData = new List<WeatherData>
            {
                new WeatherData { CityName = "London", Temperature = 15.5, ApiId = "123" },
                new WeatherData { CityName = "Paris", Temperature = 18.2, ApiId = "456" }
            };

            await _context.WeatherData.AddRangeAsync(weatherData);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetAllAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.Should().BeInDescendingOrder(w => w.LastUpdated);
        }

        [Fact]
        public async Task GetByCityNameAsync_ShouldReturnMatchingCity()
        {
            // Arrange
            var weatherData = new WeatherData 
            { 
                CityName = "London", 
                Temperature = 15.5,
                ApiId = "123",
                LastUpdated = DateTime.UtcNow
            };

            await _context.WeatherData.AddAsync(weatherData);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetByCityNameAsync("London");

            // Assert
            result.Should().NotBeNull();
            result.CityName.Should().Be("London");
            result.Temperature.Should().Be(15.5);
        }

        [Fact]
        public async Task GetByCityNameAsync_ShouldBeCaseInsensitive()
        {
            // Arrange
            var weatherData = new WeatherData 
            { 
                CityName = "London", 
                Temperature = 15.5,
                ApiId = "123"
            };

            await _context.WeatherData.AddAsync(weatherData);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetByCityNameAsync("LONDON");

            // Assert
            result.Should().NotBeNull();
            result.CityName.Should().Be("London");
        }

        [Fact]
        public async Task GetByCityNameAsync_WhenNotFound_ShouldReturnNull()
        {
            // Act
            var result = await _repository.GetByCityNameAsync("NonExistentCity");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetByApiIdAsync_ShouldReturnMatchingWeatherData()
        {
            // Arrange
            var apiId = "12345";
            var weatherData = new WeatherData 
            { 
                CityName = "London", 
                Temperature = 15.5,
                ApiId = apiId
            };

            await _context.WeatherData.AddAsync(weatherData);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetByApiIdAsync(apiId);

            // Assert
            result.Should().NotBeNull();
            result.ApiId.Should().Be(apiId);
            result.CityName.Should().Be("London");
        }

        [Fact]
        public async Task AddAsync_ShouldAddWeatherData()
        {
            // Arrange
            var weatherData = new WeatherData 
            { 
                CityName = "London", 
                Temperature = 15.5,
                ApiId = "123",
                LastUpdated = DateTime.UtcNow
            };

            // Act
            await _repository.AddAsync(weatherData);
            await _repository.SaveChangesAsync();

            // Assert
            var result = await _context.WeatherData.FirstOrDefaultAsync(w => w.CityName == "London");
            result.Should().NotBeNull();
            result.Temperature.Should().Be(15.5);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateWeatherData()
        {
            // Arrange
            var weatherData = new WeatherData 
            { 
                CityName = "London", 
                Temperature = 15.5,
                ApiId = "123"
            };

            await _context.WeatherData.AddAsync(weatherData);
            await _context.SaveChangesAsync();

            // Act
            weatherData.Temperature = 20.0;
            await _repository.UpdateAsync(weatherData);
            await _repository.SaveChangesAsync();

            // Assert
            var result = await _context.WeatherData.FirstOrDefaultAsync(w => w.CityName == "London");
            result.Should().NotBeNull();
            result.Temperature.Should().Be(20.0);
        }

        [Fact]
        public async Task GetAllAsync_WithMultipleRecords_ShouldOrderByLastUpdatedDescending()
        {
            // Arrange
            var now = DateTime.UtcNow;
            var weatherData = new List<WeatherData>
            {
                new WeatherData { CityName = "London", Temperature = 15.5, ApiId = "1", LastUpdated = now.AddHours(-2) },
                new WeatherData { CityName = "Paris", Temperature = 18.2, ApiId = "2", LastUpdated = now },
                new WeatherData { CityName = "Berlin", Temperature = 12.0, ApiId = "3", LastUpdated = now.AddHours(-1) }
            };

            await _context.WeatherData.AddRangeAsync(weatherData);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetAllAsync();

            // Assert
            result.Should().HaveCount(3);
            result.First().CityName.Should().Be("Paris");
            result.Last().CityName.Should().Be("London");
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}

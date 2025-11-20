using LetsReg.Server.Data;
using LetsReg.Server.Models;
using LetsReg.Server.Repositories;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;

namespace LetsReg.Tests.Repositories
{
    public class CityRepositoryTests : IDisposable
    {
        private readonly WeatherDbContext _context;
        private readonly CityRepository _repository;

        public CityRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<WeatherDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new WeatherDbContext(options);
            _repository = new CityRepository(_context);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllCities()
        {
            // Arrange
            var cities = new List<City>
            {
                new City { ApiId = 123, Name = "London", Country = "GB", IsActive = true },
                new City { ApiId = 456, Name = "Paris", Country = "FR", IsActive = true },
                new City { ApiId = 789, Name = "Berlin", Country = "DE", IsActive = false }
            };

            await _context.Cities.AddRangeAsync(cities);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetAllAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(3);
        }

        [Fact]
        public async Task GetActiveAsync_ShouldReturnOnlyActiveCities()
        {
            // Arrange
            var cities = new List<City>
            {
                new City { ApiId = 123, Name = "London", Country = "GB", IsActive = true },
                new City { ApiId = 456, Name = "Paris", Country = "FR", IsActive = true },
                new City { ApiId = 789, Name = "Berlin", Country = "DE", IsActive = false }
            };

            await _context.Cities.AddRangeAsync(cities);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetActiveAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.Should().AllSatisfy(c => c.IsActive.Should().BeTrue());
        }

        [Fact]
        public async Task GetByApiIdAsync_ShouldReturnMatchingCity()
        {
            // Arrange
            var city = new City 
            { 
                ApiId = 123, 
                Name = "London", 
                Country = "GB", 
                IsActive = true 
            };

            await _context.Cities.AddAsync(city);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetByApiIdAsync(123);

            // Assert
            result.Should().NotBeNull();
            result.ApiId.Should().Be(123);
            result.Name.Should().Be("London");
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnMatchingCity()
        {
            // Arrange
            var city = new City 
            { 
                ApiId = 123, 
                Name = "London", 
                Country = "GB", 
                IsActive = true 
            };

            await _context.Cities.AddAsync(city);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetByIdAsync(city.Id);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(city.Id);
            result.Name.Should().Be("London");
        }

        [Fact]
        public async Task SearchByNameAsync_ShouldReturnMatchingCities()
        {
            // Arrange
            var cities = new List<City>
            {
                new City { ApiId = 123, Name = "London", Country = "GB", IsActive = true },
                new City { ApiId = 456, Name = "London", Country = "CA", IsActive = true },
                new City { ApiId = 789, Name = "Paris", Country = "FR", IsActive = true }
            };

            await _context.Cities.AddRangeAsync(cities);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.SearchByNameAsync("London", 10);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.Should().AllSatisfy(c => c.Name.Should().Contain("London"));
        }

        [Fact]
        public async Task SearchByNameAsync_ShouldRespectLimit()
        {
            // Arrange
            var cities = Enumerable.Range(1, 100)
                .Select(i => new City 
                { 
                    ApiId = i, 
                    Name = $"City{i}", 
                    Country = "US", 
                    IsActive = true 
                })
                .ToList();

            await _context.Cities.AddRangeAsync(cities);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.SearchByNameAsync("City", 10);

            // Assert
            result.Should().HaveCount(10);
        }

        [Fact]
        public async Task SearchByNameAsync_ShouldOnlyReturnActiveCities()
        {
            // Arrange
            var cities = new List<City>
            {
                new City { ApiId = 123, Name = "London", Country = "GB", IsActive = true },
                new City { ApiId = 456, Name = "London", Country = "CA", IsActive = false }
            };

            await _context.Cities.AddRangeAsync(cities);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.SearchByNameAsync("London", 10);

            // Assert
            result.Should().HaveCount(1);
            result.First().IsActive.Should().BeTrue();
        }

        [Fact]
        public async Task AddAsync_ShouldAddCity()
        {
            // Arrange
            var city = new City 
            { 
                ApiId = 123, 
                Name = "London", 
                Country = "GB", 
                Latitude = 51.5074,
                Longitude = -0.1278,
                IsActive = true 
            };

            // Act
            await _repository.AddAsync(city);
            await _repository.SaveChangesAsync();

            // Assert
            var result = await _context.Cities.FirstOrDefaultAsync(c => c.Name == "London");
            result.Should().NotBeNull();
            result.ApiId.Should().Be(123);
        }

        [Fact]
        public async Task AddRangeAsync_ShouldAddMultipleCities()
        {
            // Arrange
            var cities = new List<City>
            {
                new City { ApiId = 123, Name = "London", Country = "GB", IsActive = true },
                new City { ApiId = 456, Name = "Paris", Country = "FR", IsActive = true }
            };

            // Act
            await _repository.AddRangeAsync(cities);
            await _repository.SaveChangesAsync();

            // Assert
            var result = await _context.Cities.ToListAsync();
            result.Should().HaveCount(2);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateCityAndLastUpdated()
        {
            // Arrange
            var originalTime = DateTime.UtcNow.AddDays(-1);
            var city = new City 
            { 
                ApiId = 123, 
                Name = "London", 
                Country = "GB", 
                IsActive = true,
                LastUpdated = originalTime
            };

            await _context.Cities.AddAsync(city);
            await _context.SaveChangesAsync();

            // Act
            city.Name = "London Updated";
            await _repository.UpdateAsync(city);
            await _repository.SaveChangesAsync();

            // Assert
            var result = await _context.Cities.FirstOrDefaultAsync(c => c.ApiId == 123);
            result.Should().NotBeNull();
            result.Name.Should().Be("London Updated");
            result.LastUpdated.Should().BeAfter(originalTime);
        }

        [Fact]
        public async Task ExistsAsync_ShouldReturnTrueIfExists()
        {
            // Arrange
            var city = new City 
            { 
                ApiId = 123, 
                Name = "London", 
                Country = "GB", 
                IsActive = true 
            };

            await _context.Cities.AddAsync(city);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.ExistsAsync(123);

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task ExistsAsync_ShouldReturnFalseIfNotExists()
        {
            // Act
            var result = await _repository.ExistsAsync(999);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task GetCountAsync_ShouldReturnCorrectCount()
        {
            // Arrange
            var cities = Enumerable.Range(1, 25)
                .Select(i => new City 
                { 
                    ApiId = i, 
                    Name = $"City{i}", 
                    Country = "US", 
                    IsActive = true 
                })
                .ToList();

            await _context.Cities.AddRangeAsync(cities);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetCountAsync();

            // Assert
            result.Should().Be(25);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}

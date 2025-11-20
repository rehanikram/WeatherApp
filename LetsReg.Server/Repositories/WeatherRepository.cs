using LetsReg.Server.Data;
using LetsReg.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace LetsReg.Server.Repositories
{
    public class WeatherRepository : IWeatherRepository
    {
        private readonly WeatherDbContext _dbContext;

        public WeatherRepository(WeatherDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<WeatherData>> GetAllAsync()
        {
            return await _dbContext.WeatherData
                .OrderByDescending(w => w.LastUpdated)
                .ToListAsync();
        }

        public async Task<WeatherData?> GetByCityNameAsync(string cityName)
        {
            return await _dbContext.WeatherData
                .Where(w => w.CityName.ToLower() == cityName.ToLower())
                .OrderByDescending(w => w.LastUpdated)
                .FirstOrDefaultAsync();
        }

        public async Task<WeatherData?> GetByApiIdAsync(string apiId)
        {
            return await _dbContext.WeatherData
                .FirstOrDefaultAsync(w => w.ApiId == apiId);
        }

        public async Task AddAsync(WeatherData weatherData)
        {
            await _dbContext.WeatherData.AddAsync(weatherData);
        }

        public async Task UpdateAsync(WeatherData weatherData)
        {
            _dbContext.WeatherData.Update(weatherData);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
}

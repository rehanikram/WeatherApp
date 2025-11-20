using LetsReg.Server.Models;

namespace LetsReg.Server.Repositories
{
    public interface IWeatherRepository
    {
        Task<List<WeatherData>> GetAllAsync();
        Task<WeatherData?> GetByCityNameAsync(string cityName);
        Task<WeatherData?> GetByApiIdAsync(string apiId);
        Task AddAsync(WeatherData weatherData);
        Task UpdateAsync(WeatherData weatherData);
        Task SaveChangesAsync();
    }
}

using LetsReg.Server.Data;
using LetsReg.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace LetsReg.Server.Repositories
{
    public interface ICityRepository
    {
        Task<List<City>> GetAllAsync();
        Task<List<City>> GetActiveAsync();
        Task<City?> GetByApiIdAsync(long apiId);
        Task<City?> GetByIdAsync(int id);
        Task<List<City>> SearchByNameAsync(string searchTerm, int limit = 50);
        Task AddAsync(City city);
        Task AddRangeAsync(IEnumerable<City> cities);
        Task UpdateAsync(City city);
        Task<bool> ExistsAsync(long apiId);
        Task<int> GetCountAsync();
        Task SaveChangesAsync();
    }

    public class CityRepository : ICityRepository
    {
        private readonly WeatherDbContext _context;

        public CityRepository(WeatherDbContext context)
        {
            _context = context;
        }

        public async Task<List<City>> GetAllAsync()
        {
            return await _context.Cities.ToListAsync();
        }

        public async Task<List<City>> GetActiveAsync()
        {
            return await _context.Cities
                .Where(c => c.IsActive)
                .ToListAsync();
        }

        public async Task<City?> GetByApiIdAsync(long apiId)
        {
            return await _context.Cities
                .FirstOrDefaultAsync(c => c.ApiId == apiId);
        }

        public async Task<City?> GetByIdAsync(int id)
        {
            return await _context.Cities.FindAsync(id);
        }

        public async Task<List<City>> SearchByNameAsync(string searchTerm, int limit = 50)
        {
            return await _context.Cities
                .Where(c => c.IsActive && c.Name.Contains(searchTerm))
                .OrderBy(c => c.Name)
                .Take(limit)
                .ToListAsync();
        }

        public async Task AddAsync(City city)
        {
            await _context.Cities.AddAsync(city);
        }

        public async Task AddRangeAsync(IEnumerable<City> cities)
        {
            await _context.Cities.AddRangeAsync(cities);
        }

        public async Task UpdateAsync(City city)
        {
            city.LastUpdated = DateTime.UtcNow;
            _context.Cities.Update(city);
        }

        public async Task<bool> ExistsAsync(long apiId)
        {
            return await _context.Cities.AnyAsync(c => c.ApiId == apiId);
        }

        public async Task<int> GetCountAsync()
        {
            return await _context.Cities.CountAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}

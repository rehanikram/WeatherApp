using AutoMapper;
using LetsReg.Server.Models;
using LetsReg.Server.Services;
using LetsReg.Server.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LetsReg.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Require authentication for all endpoints
    public class WeatherForecastController : ControllerBase
    {
        private readonly ILogger<WeatherForecastController> _logger;
        private readonly IWeatherService _weatherService;
        private readonly IMapper _mapper;

        public WeatherForecastController(
            ILogger<WeatherForecastController> logger,
            IWeatherService weatherService,
            IMapper mapper)
        {
            _logger = logger;
            _weatherService = weatherService;
            _mapper = mapper;
        }

        /// <summary>
        /// Get all weather data with filtering, sorting, and pagination
        /// </summary>
        [HttpGet]
        [AllowAnonymous] // Allow public access to list
        public async Task<IActionResult> GetWeatherList([FromQuery] WeatherQueryParameters queryParams)
        {
            try
            {
                var (data, totalCount) = await _weatherService.GetFilteredWeatherDataAsync(queryParams);
                var viewModels = _mapper.Map<List<WeatherListViewModel>>(data);

                var result = new PagedResult<WeatherListViewModel>
                {
                    Data = viewModels,
                    TotalCount = totalCount,
                    PageNumber = queryParams.PageNumber,
                    PageSize = queryParams.PageSize
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving weather data");
                return StatusCode(500, "An error occurred while retrieving weather data");
            }
        }

        /// <summary>
        /// Get detailed weather information by ID
        /// </summary>
        [HttpGet("{id}")]
        [AllowAnonymous] // Allow public access to details
        public async Task<IActionResult> GetWeatherDetail(int id)
        {
            try
            {
                var weatherData = await _weatherService.GetWeatherByIdAsync(id);
                if (weatherData == null)
                {
                    return NotFound($"Weather data with ID {id} not found");
                }

                var viewModel = _mapper.Map<WeatherDetailViewModel>(weatherData);
                return Ok(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving weather data for ID {id}");
                return StatusCode(500, "An error occurred while retrieving weather data");
            }
        }

        /// <summary>
        /// Get weather data by city name
        /// </summary>
        [HttpGet("city/{cityName}")]
        [AllowAnonymous] // Allow public access
        public async Task<IActionResult> GetByCity(string cityName)
        {
            try
            {
                var weatherData = await _weatherService.GetWeatherByCityAsync(cityName);
                if (weatherData == null)
                {
                    return NotFound($"Weather data for {cityName} not found");
                }

                var viewModel = _mapper.Map<WeatherDetailViewModel>(weatherData);
                return Ok(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving weather data for {cityName}");
                return StatusCode(500, "An error occurred while retrieving weather data");
            }
        }

        /// <summary>
        /// Get all cities list
        /// </summary>
        [HttpGet("cities")]
        [AllowAnonymous] // Allow public access
        public async Task<IActionResult> GetCities()
        {
            try
            {
                var weatherData = await _weatherService.GetAllWeatherDataAsync();
                var cities = weatherData
                    .Select(w => new { w.CityName, w.Id })
                    .OrderBy(c => c.CityName)
                    .ToList();

                return Ok(cities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving cities list");
                return StatusCode(500, "An error occurred while retrieving cities list");
            }
        }

        /// <summary>
        /// Manually trigger weather data sync (Admin only)
        /// </summary>
        [HttpPost("sync")]
        [Authorize(Roles = "Admin")] // Only admins can trigger sync
        public async Task<IActionResult> TriggerSync()
        {
            try
            {
                await _weatherService.SyncWeatherDataAsync();
                return Ok(new { message = "Weather data sync completed successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during manual weather sync");
                return StatusCode(500, "An error occurred during weather sync");
            }
        }
    }
}

using LetsReg.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LetsReg.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CitiesController : ControllerBase
    {
        private readonly ICityService _cityService;
        private readonly ILogger<CitiesController> _logger;

        public CitiesController(ICityService cityService, ILogger<CitiesController> logger)
        {
            _cityService = cityService;
            _logger = logger;
        }

        /// <summary>
        /// Get all active cities
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetCities()
        {
            try
            {
                var cities = await _cityService.GetActiveCitiesAsync();
                return Ok(cities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving cities");
                return StatusCode(500, "An error occurred while retrieving cities");
            }
        }

        /// <summary>
        /// Search cities by name
        /// </summary>
        [HttpGet("search")]
        [AllowAnonymous]
        public async Task<IActionResult> SearchCities([FromQuery] string query, [FromQuery] int limit = 50)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                {
                    return BadRequest("Search query cannot be empty");
                }

                if (limit < 1 || limit > 100)
                {
                    return BadRequest("Limit must be between 1 and 100");
                }

                var cities = await _cityService.SearchCitiesAsync(query, limit);
                return Ok(cities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error searching cities with query: {query}");
                return StatusCode(500, "An error occurred while searching cities");
            }
        }

        /// <summary>
        /// Get city by ID
        /// </summary>
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCity(int id)
        {
            try
            {
                var city = await _cityService.GetCityByIdAsync(id);
                if (city == null)
                {
                    return NotFound($"City with ID {id} not found");
                }

                return Ok(city);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving city with ID: {id}");
                return StatusCode(500, "An error occurred while retrieving city");
            }
        }

        /// <summary>
        /// Get total count of cities in database
        /// </summary>
        [HttpGet("count")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCityCount()
        {
            try
            {
                var count = await _cityService.GetCityCountAsync();
                return Ok(new { count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving city count");
                return StatusCode(500, "An error occurred while retrieving city count");
            }
        }

        /// <summary>
        /// Trigger manual city sync (Admin only)
        /// </summary>
        [HttpPost("sync")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> TriggerCitySync()
        {
            try
            {
                _logger.LogInformation("Manual city sync triggered");
                var success = await _cityService.SyncCitiesFromOpenWeatherAsync();

                if (success)
                {
                    return Ok(new { message = "City sync completed successfully" });
                }
                else
                {
                    return StatusCode(500, "City sync failed. Check logs for details.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during manual city sync");
                return StatusCode(500, "An error occurred during city sync");
            }
        }
    }
}

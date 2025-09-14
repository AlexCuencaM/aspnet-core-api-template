using API.DTO;
using API.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController(IWeatherForecastService weatherForecastService, ILogger<WeatherForecastController> logger) : ControllerBase
    {
        private readonly IWeatherForecastService _service = weatherForecastService;
        private readonly ILogger<WeatherForecastController> _logger = logger;
        [HttpGet(Name = "GetWeatherForecast")]
        public async Task<IEnumerable<WeatherForecastDTO>>  GetAsync()
        {
            var results = await _service.GetAllAsync();
            return results;
                
        }
    }
}

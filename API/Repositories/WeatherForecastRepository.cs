using API.Models;

namespace API.Repositories;

public class WeatherForecastRepository(WeatherContext context) : IWeatherForecastRepository
{
    
    private readonly WeatherContext _context = context;
    IQueryable<WeatherForecast> IWeatherForecastRepository.GetAllAsync()
    {
        var query = _context.WeatherForecasts;
        return query;
    }
}
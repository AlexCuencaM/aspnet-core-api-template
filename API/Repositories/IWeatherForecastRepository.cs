using API.Models;
namespace API.Repositories;
public interface IWeatherForecastRepository
{
    public IQueryable<WeatherForecast> GetAllAsync();
}

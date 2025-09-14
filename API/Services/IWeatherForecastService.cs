using API.DTO;

namespace API.Services;

public interface IWeatherForecastService
{
    public Task<List<WeatherForecastDTO>> GetAllAsync();
}

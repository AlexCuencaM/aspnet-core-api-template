using API.DTO;
using API.Repositories;
using Microsoft.EntityFrameworkCore;
namespace API.Services;
public class WeatherForecastService(IWeatherForecastRepository repository) : IWeatherForecastService
{
    private readonly IWeatherForecastRepository _repository = repository;
    public async Task<List<WeatherForecastDTO>> GetAllAsync()
    {
        var dtos = await _repository.GetAllAsync()
        .Select(entity => new WeatherForecastDTO
        {
            Date = DateOnly.FromDateTime(entity.CreateAt),
            TemperatureC = entity.TemperatureC,
            Summary = entity.Summary
        })
        .ToListAsync();
        return dtos;
    }
}

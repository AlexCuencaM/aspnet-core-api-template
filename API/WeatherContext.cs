using API.Models;
using Microsoft.EntityFrameworkCore;
namespace API;
public class WeatherContext(DbContextOptions<WeatherContext> options): DbContext(options)
{
    public DbSet<WeatherForecast> WeatherForecasts { get; set; }
}

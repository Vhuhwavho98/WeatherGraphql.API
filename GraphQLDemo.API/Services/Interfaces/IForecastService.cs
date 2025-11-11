using GraphQLDemo.API.Models;

namespace GraphQLDemo.API.Services.Interfaces
{
    public interface IForecastService
    {
        Task<WeatherForecast> GetForecastAsync(double lat, double lon, string timezone = "auto", int days = 7);
    }
}

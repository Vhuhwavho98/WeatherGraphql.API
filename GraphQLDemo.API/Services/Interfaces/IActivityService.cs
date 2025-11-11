using GraphQLDemo.API.Models;

namespace GraphQLDemo.API.Services
{
    public interface IActivityService
    {
        ActivityRanking ComputeRanking(WeatherForecast weatherForecast);
    }
}

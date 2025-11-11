using GraphQLDemo.API.Models;

public class WeatherForecastInput
{
    public List<DailyPoint> Daily { get; set; } = new List<DailyPoint>();
}

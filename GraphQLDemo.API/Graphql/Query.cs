using GraphQLDemo.API.Models;
using GraphQLDemo.API.Services;
using GraphQLDemo.API.Services.Interfaces;

public class Query
{
    private readonly IGeocodingService _geocodingService;
    private readonly IForecastService _forecastService;
    private readonly IActivityService _activityService;

    public Query(
        IGeocodingService geocodingService,
        IForecastService forecastService,
        IActivityService activityService)
    {
        _geocodingService = geocodingService;
        _forecastService = forecastService;
        _activityService = activityService;
    }

    public Task<IEnumerable<CitySuggestion>> GetCitySuggestions(string name)
        => _geocodingService.SearchAsync(name);

    public Task<WeatherForecast> GetForecast(double latitude, double longitude)
        => _forecastService.GetForecastAsync(latitude, longitude);

    public ActivityRanking GetActivityRanking(WeatherForecast forecast)
        => _activityService.ComputeRanking(forecast);

    public Task<WeatherForecast> Forecast(double latitude, double longitude)
    => _forecastService.GetForecastAsync(latitude, longitude);

    public ActivityRanking ActivityRanking(WeatherForecastInput forecastInput)
    {

        var forecast = new WeatherForecast
        {
            Daily = forecastInput.Daily.Select(d => new DailyPoint
            {
                Date = d.Date,
                TempMin = d.TempMin,
                TempMax = d.TempMax,
                PrecipitationSum = d.PrecipitationSum,
                SnowfallSum = d.SnowfallSum,
                WindspeedMax = d.WindspeedMax,
                CloudcoverMean = d.CloudcoverMean
            }).ToList()
        };

        return _activityService.ComputeRanking(forecast);
    }
}

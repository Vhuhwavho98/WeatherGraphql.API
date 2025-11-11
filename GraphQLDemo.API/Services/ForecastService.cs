using GraphQLDemo.API.Models;
using GraphQLDemo.API.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using System.Net.Http;
using System.Text.Json;

public class ForecastService : IForecastService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IMemoryCache _memoryCache;

    public ForecastService(IHttpClientFactory httpClientFactory, IMemoryCache memoryCache)
    {
        _httpClientFactory = httpClientFactory;
        _memoryCache = memoryCache;
    }

    public async Task<WeatherForecast> GetForecastAsync(double lat, double lon, string timezone = "auto", int days = 7)
    {
        if (double.IsNaN(lat) || double.IsNaN(lon))
            throw new ArgumentException("Invalid latitude or longitude.");

        if (string.IsNullOrWhiteSpace(timezone))
            timezone = "auto";

        string cacheKey = $"forecast:{lat}:{lon}:{days}:{timezone}";
        if (_memoryCache.TryGetValue(cacheKey, out WeatherForecast cached))
            return cached;

        var client = _httpClientFactory.CreateClient();
        var tz = Uri.EscapeDataString(timezone);

        var url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}" +
                  "&daily=temperature_2m_max,temperature_2m_min,precipitation_sum,snowfall_sum,windspeed_10m_max,cloudcover_mean" +
                  $"&timezone={tz}&forecast_days={days}";

        var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();

        using var stream = await response.Content.ReadAsStreamAsync();
        var doc = await JsonDocument.ParseAsync(stream);

        var forecast = new WeatherForecast { Daily = new List<DailyPoint>() };

        if (doc.RootElement.TryGetProperty("daily", out var daily))
        {
            var dates = daily.GetProperty("time").EnumerateArray().Select(d => d.GetString()!).ToArray();
            var tMin = daily.GetProperty("temperature_2m_min").EnumerateArray().Select(d => d.GetDouble()).ToArray();
            var tMax = daily.GetProperty("temperature_2m_max").EnumerateArray().Select(d => d.GetDouble()).ToArray();
            var prec = daily.GetProperty("precipitation_sum").EnumerateArray().Select(d => d.GetDouble()).ToArray();
            var snow = daily.GetProperty("snowfall_sum").EnumerateArray().Select(d => d.GetDouble()).ToArray();
            var wind = daily.GetProperty("windspeed_10m_max").EnumerateArray().Select(d => d.GetDouble()).ToArray();
            var cloud = daily.GetProperty("cloudcover_mean").EnumerateArray().Select(d => d.GetDouble()).ToArray();

            for (int i = 0; i < dates.Length; i++)
            {
                forecast.Daily.Add(new DailyPoint
                {
                    Date = dates[i],
                    TempMin = tMin[i],
                    TempMax = tMax[i],
                    PrecipitationSum = prec[i],
                    SnowfallSum = snow[i],
                    WindspeedMax = wind[i],
                    CloudcoverMean = cloud[i]
                });
            }
        }

        _memoryCache.Set(cacheKey, forecast, TimeSpan.FromMinutes(10));
        return forecast;
    }
}

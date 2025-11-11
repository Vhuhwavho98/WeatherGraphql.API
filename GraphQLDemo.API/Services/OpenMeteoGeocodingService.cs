using GraphQLDemo.API.Models;
using GraphQLDemo.API.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace GraphQLDemo.API.Services
{
    public class OpenMeteoGeocodingService : IGeocodingService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IMemoryCache _memoryCache;

        public OpenMeteoGeocodingService(IHttpClientFactory httpClientFactory, IMemoryCache memoryCache)
        {
            _httpClientFactory = httpClientFactory;
            _memoryCache = memoryCache;
        }

        public async Task<IEnumerable<CitySuggestion>> SearchAsync(string name, int count = 10)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length < 2)
                return Array.Empty<CitySuggestion>();

            var key = $"geocode:{name}:{count}";
            if (_memoryCache.TryGetValue(key, out IEnumerable<CitySuggestion> cached))
                return cached;

            var client = _httpClientFactory.CreateClient();
            var encodedName = Uri.EscapeDataString(name);
            var url = $"https://geocoding-api.open-meteo.com/v1/search?name={encodedName}&count={count}";

            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync();
            var doc = await System.Text.Json.JsonDocument.ParseAsync(stream);

            var list = new List<CitySuggestion>();

            if (doc.RootElement.TryGetProperty("results", out var results))
            {
                foreach (var el in results.EnumerateArray())
                {
                    list.Add(new CitySuggestion
                    {
                        Id = $"{el.GetProperty("latitude").GetDouble()}:{el.GetProperty("longitude").GetDouble()}:{el.GetProperty("name").GetString()}",
                        Name = el.GetProperty("name").GetString() ?? string.Empty,
                        Country = el.TryGetProperty("country", out var c) ? c.GetString() : null,
                 
                        Latitude = el.GetProperty("latitude").GetDouble(),
                        Longitude = el.GetProperty("longitude").GetDouble(),
                    });
                }
            }

            _memoryCache.Set(key, list, TimeSpan.FromMinutes(5));
            return list;
        }
    }
}

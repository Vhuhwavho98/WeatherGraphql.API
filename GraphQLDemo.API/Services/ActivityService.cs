using GraphQLDemo.API.Models;

namespace GraphQLDemo.API.Services
{
    public class ActivityService : IActivityService
    {
        public ActivityService()
        {
            // No need for IForecastService here if we receive WeatherForecast as parameter
        }

        public ActivityRanking ComputeRanking(WeatherForecast forecast)
        {
            var days = forecast.Daily ?? new List<DailyPoint>();
            if (!days.Any())
            {
                var fallback = new List<ActivityScore>
                {
                    new ActivityScore("Skiing", 10, "no data"),
                    new ActivityScore("Surfing", 10, "no data"),
                    new ActivityScore("Indoor sightseeing", 10, "no data"),
                    new ActivityScore("Outdoor sightseeing", 10, "no data"),
                };
                return new ActivityRanking(fallback, "No daily data available");
            }

            int coldDays = 0, snowDays = 0, wetDays = 0, calmDays = 0, windyDays = 0, mildDays = 0;

            //foreach (var d in days)
            //{
            //    var tmin = d.TempMin ?? double.NaN;
            //    var tmax = d.TempMax ?? double.NaN;
            //    var prec = d.PrecipitationSum ?? 0;
            //    var snow = d.SnowfallSum ?? 0;
            //    var wind = d.WindspeedMax ?? 0;
            //    var cloud = d.CloudcoverMean ?? 0;

            //    if (!double.IsNaN(tmax) && tmax <= 0) coldDays++; // freezing
            //    if (snow >= 1 || prec >= 5) snowDays++;
            //    if (prec >= 2 || snow >= 1) wetDays++;
            //    if (wind < 10) calmDays++; else windyDays++;
            //    if (!double.IsNaN(tmax) && tmax >= 12 && tmax <= 28 && prec < 2 && wind < 15) mildDays++;
            //}

            var total = days.Count;
            double skiingScore = Math.Min(100, Math.Round(((coldDays * 0.6 + snowDays * 1.5) / total) * 100));
            double surfingScore = Math.Min(100, Math.Round(((windyDays * 1.2) / total) * 100));
            double indoorScore = Math.Min(100, Math.Round(((wetDays * 1.4 + (total - mildDays) * 0.3) / total) * 100));
            double outdoorScore = Math.Min(100, Math.Round(((mildDays * 1.5 + calmDays * 0.4) / total) * 100));

            var scores = new List<ActivityScore>
            {
                new ActivityScore("Skiing", skiingScore, $"{coldDays}/{total} cold days, {snowDays} snow/wet days"),
                new ActivityScore("Surfing", surfingScore, $"{windyDays}/{total} windy days (wind proxy)"),
                new ActivityScore("Indoor sightseeing", indoorScore, $"{wetDays}/{total} wet days"),
                new ActivityScore("Outdoor sightseeing", outdoorScore, $"{mildDays}/{total} mild days")
            };

            scores = scores.OrderByDescending(s => s.Score).ToList();
            var summary = $"Analyzed {total} day(s): cold={coldDays}, snow={snowDays}, wet={wetDays}, windy={windyDays}, mild={mildDays}.";

            return new ActivityRanking(scores, summary);
        }
    }
}

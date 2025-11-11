namespace GraphQLDemo.API.Models
{
    public class WeatherForecast
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Timezone { get; set; }
        public List<HourlyPoint> Hours { get; set; }
        public List<DailyPoint> Daily { get; set; } = new List<DailyPoint>();
    }
}

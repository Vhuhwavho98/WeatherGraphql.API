namespace GraphQLDemo.API.Models
{
    public class HourlyPoint
    {
        public DateTime Time { get; set; }
        public double HighestTempareture { get; set; }
        public double LowestTempareture { get; set; }
        public double Snowfall { get; set; }
        public double Precipitation { get; set; }
        public double Windspeed10m { get; set; }
        public double Cloudcover { get; set; }


    }
}

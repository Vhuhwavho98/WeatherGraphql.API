namespace GraphQLDemo.API.Models
{
    public class DailyPoint
    {
        public string Date { get; set; }
        public double TempMax { get; set; }
        public double TempMin { get; set; }
        public double PrecipitationSum { get; set; }
        public double SnowfallSum { get; set; }
        public double Precipitation { get; set; }
        public double WindspeedMax { get; set; }
        public double CloudcoverMean { get; set; }
    }
}

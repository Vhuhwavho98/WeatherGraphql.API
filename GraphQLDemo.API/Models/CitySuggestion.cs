namespace GraphQLDemo.API.Models
{
    public record CitySuggestion
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Population { get; set; }
        public string Country { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Timezone { get; set; }


    }
}

namespace GraphQLDemo.API.Models
{
    public class ActivityRanking
    {
        public List<ActivityScore> Scores { get; set; }
        public string Summary { get; set; }

        public ActivityRanking(List<ActivityScore> scores, string summary)
        {
            Scores = scores;
            Summary = summary;
        }
    }
}

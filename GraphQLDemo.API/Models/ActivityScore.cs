namespace GraphQLDemo.API.Models
{
    public class ActivityScore
    {
        public string Activity { get; set; }
        public double Score { get; set; }
        public string Reason { get; set; }
        public ActivityScore(string activity, double score, string reason)
        {
            Activity = activity;
            Score = score;
            Reason = reason;
        }
    }
}

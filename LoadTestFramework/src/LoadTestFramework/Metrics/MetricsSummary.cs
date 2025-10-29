namespace LoadTestFramework.Metrics
{
    public class MetricsSummary
    {
        public int TotalRequests { get; set; }
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public double AverageResponseTimeMs { get; set; }
        public string[]? Errors { get; set; }
    }
}

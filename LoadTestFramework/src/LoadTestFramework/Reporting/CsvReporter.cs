using LoadTestFramework.Metrics;

namespace LoadTestFramework.Reporting
{
    public class CsvReporter(string filePath) : IReporter
    {
        public void Report(MetricsSummary summary)
        {
            using var writer = new StreamWriter(filePath, append: false);
            writer.WriteLine("TotalRequests,SuccessCount,FailureCount,AverageResponseTimeMs");
            writer.WriteLine($"{summary.TotalRequests},{summary.SuccessCount},{summary.FailureCount},{summary.AverageResponseTimeMs}");

            if (summary.Errors?.Length > 0)
            {
                writer.WriteLine("Errors");
                foreach (var error in summary.Errors)
                {
                    writer.WriteLine(error);
                }
            }
        }
    }
}

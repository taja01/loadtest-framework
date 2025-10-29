using LoadTestFramework.Metrics;
using Microsoft.Extensions.Logging;

namespace LoadTestFramework.Reporting
{
    public class ConsoleReporter(ILogger<ConsoleReporter> logger) : IReporter
    {
        public void Report(MetricsSummary summary)
        {
            logger.LogInformation("Load Test Results:");
            logger.LogInformation("Total Requests: {Total}", summary.TotalRequests);
            logger.LogInformation("Success: {Success}", summary.SuccessCount);
            logger.LogInformation("Failures: {Failures}", summary.FailureCount);
            logger.LogInformation("Average Response Time (ms): {Avg}", summary.AverageResponseTimeMs);

            if (summary.Errors?.Length > 0)
            {
                logger.LogWarning("Errors:");
                foreach (var error in summary.Errors)
                {
                    logger.LogWarning("Error: {error}", error);
                }
            }
        }
    }
}

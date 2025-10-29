using LoadTestFramework.Metrics;
using Microsoft.Extensions.Logging;

namespace LoadTestFramework
{
    public class LoadTestJob(
        int concurrency,
        TimeSpan duration,
        List<Scenario> scenarios,
        MetricsCollector metricsCollector,
        ILogger<LoadTestJob> logger)
    {
        public int Concurrency { get; } = concurrency;
        public TimeSpan Duration { get; } = duration;
        public List<Scenario> Scenarios { get; } = scenarios;

        public async Task RunAsync()
        {
            logger.LogInformation("Starting load test: {Concurrency} users for {Duration} seconds.", Concurrency, Duration.TotalSeconds);

            var cts = new CancellationTokenSource(Duration);
            var tasks = new List<Task>();

            for (int i = 0; i < Concurrency; i++)
            {
                tasks.Add(Task.Run(async () =>
                {
                    while (!cts.Token.IsCancellationRequested)
                    {
                        foreach (var scenario in Scenarios)
                        {
                            var start = DateTime.UtcNow;
                            try
                            {
                                await scenario.ExecuteAsync(cts.Token);
                                var elapsed = DateTime.UtcNow - start;
                                metricsCollector.RecordResponse(elapsed, true);
                            }
                            catch (Exception ex)
                            {
                                var elapsed = DateTime.UtcNow - start;
                                metricsCollector.RecordResponse(elapsed, false, ex.Message);
                                logger.LogError(ex, "Scenario execution failed.");
                            }
                        }
                    }
                }, cts.Token));
            }

            await Task.WhenAll(tasks);

            logger.LogInformation("Load test completed.");
        }
    }
}
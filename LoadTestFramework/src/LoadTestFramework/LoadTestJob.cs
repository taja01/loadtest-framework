using Microsoft.Extensions.Logging;

namespace LoadTestFramework
{
    public class LoadTestJob(int concurrency, TimeSpan duration, List<Scenario> scenarios, ILogger<LoadTestJob> logger)
    {
        public int Concurrency { get; set; } = concurrency;
        public TimeSpan Duration { get; set; } = duration;
        public List<Scenario> Scenarios { get; set; } = scenarios;

        public async Task RunAsync()
        {
            logger.LogWarning("Starting load test: {Concurrency} users for {Duration.TotalSeconds} seconds.", Concurrency, Duration.TotalSeconds);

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
                            await scenario.ExecuteAsync(cts.Token);
                        }
                    }
                }, cts.Token));
            }

            await Task.WhenAll(tasks);

            logger.LogWarning("Load test completed.");
        }
    }
}

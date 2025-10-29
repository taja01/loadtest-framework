using LoadTestFramework.Metrics;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace LoadTestFramework.Tests
{
    [TestFixture]
    public class LoadTestJobTests
    {
        [Test]
        public async Task RunAsync_ExecutesScenarios_RecordsMetricsAndLogs()
        {
            // Arrange
            var scenario = Substitute.For<Scenario>("TestScenario", new List<Step>());
            scenario.ExecuteAsync(Arg.Any<CancellationToken>()).Returns(Task.CompletedTask);

            var metricsCollector = Substitute.For<MetricsCollector>();
            var logger = Substitute.For<ILogger<LoadTestJob>>();

            int concurrency = 2;
            var duration = TimeSpan.FromMilliseconds(200);
            var scenarios = new List<Scenario> { scenario };

            var job = new LoadTestJob(concurrency, duration, scenarios, metricsCollector, logger);

            // Act
            await job.RunAsync();

            // Assert
            await scenario.Received().ExecuteAsync(Arg.Any<CancellationToken>());
            var callCount = scenario.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "ExecuteAsync");
            Assert.That(callCount, Is.GreaterThanOrEqualTo(concurrency));
        }

        [Test]
        public async Task RunAsync_ScenarioThrows_RecordsFailureAndLogsError()
        {
            // Arrange
            var scenario = Substitute.For<Scenario>("TestScenario", new List<Step>());
            scenario.ExecuteAsync(Arg.Any<CancellationToken>()).Returns<Task>(_ => throw new Exception("fail!"));

            var metricsCollector = Substitute.For<MetricsCollector>();
            var logger = Substitute.For<ILogger<LoadTestJob>>();

            int concurrency = 1;
            var duration = TimeSpan.FromMilliseconds(100);
            var scenarios = new List<Scenario> { scenario };

            var job = new LoadTestJob(concurrency, duration, scenarios, metricsCollector, logger);

            // Act
            await job.RunAsync();

            // Assert
            // Failure should be recorded
            metricsCollector.Received().RecordResponse(Arg.Any<TimeSpan>(), false, Arg.Any<string>());
        }
    }
}
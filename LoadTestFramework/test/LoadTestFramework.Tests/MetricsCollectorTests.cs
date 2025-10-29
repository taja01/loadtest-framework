using LoadTestFramework.Metrics;

namespace LoadTestFramework.Tests
{
    [TestFixture]
    public class MetricsCollectorTests
    {
        [Test]
        public void RecordResponse_Success_IncrementsSuccessCountAndRecordsTime()
        {
            var collector = new MetricsCollector();
            var duration = TimeSpan.FromMilliseconds(100);

            collector.RecordResponse(duration, true);

            var summary = collector.GetSummary();

            Assert.Multiple(() =>
            {
                Assert.That(summary.SuccessCount, Is.EqualTo(1));
                Assert.That(summary.FailureCount, Is.EqualTo(0));
                Assert.That(summary.TotalRequests, Is.EqualTo(1));
                Assert.That(summary.AverageResponseTimeMs, Is.EqualTo(100));
                Assert.That(summary.Errors, Is.Empty);
            });
        }

        [Test]
        public void RecordResponse_Failure_IncrementsFailureCountAndRecordsError()
        {
            var collector = new MetricsCollector();
            var duration = TimeSpan.FromMilliseconds(200);
            var errorMsg = "Something went wrong";

            collector.RecordResponse(duration, false, errorMsg);

            var summary = collector.GetSummary();

            Assert.Multiple(() =>
            {
                Assert.That(summary.SuccessCount, Is.EqualTo(0));
                Assert.That(summary.FailureCount, Is.EqualTo(1));
                Assert.That(summary.TotalRequests, Is.EqualTo(1));
                Assert.That(summary.AverageResponseTimeMs, Is.EqualTo(200));
                Assert.That(summary.Errors, Is.Not.Empty);
            });
            Assert.That(summary.Errors[0], Is.EqualTo(errorMsg));
        }

        [Test]
        public void GetSummary_MultipleResponses_CalculatesAverageAndTotals()
        {
            var collector = new MetricsCollector();

            collector.RecordResponse(TimeSpan.FromMilliseconds(100), true);
            collector.RecordResponse(TimeSpan.FromMilliseconds(200), false, "Error1");
            collector.RecordResponse(TimeSpan.FromMilliseconds(300), true);

            var summary = collector.GetSummary();

            Assert.That(summary.SuccessCount, Is.EqualTo(2));
            Assert.That(summary.FailureCount, Is.EqualTo(1));
            Assert.That(summary.TotalRequests, Is.EqualTo(3));
            Assert.That(summary.AverageResponseTimeMs, Is.EqualTo((100 + 200 + 300) / 3.0));
            Assert.That(summary.Errors, Has.Length.EqualTo(1));
            Assert.That(summary.Errors[0], Is.EqualTo("Error1"));
        }

        [Test]
        public void GetSummary_NoResponses_ReturnsZeroes()
        {
            var collector = new MetricsCollector();

            var summary = collector.GetSummary();

            Assert.Multiple(() =>
            {
                Assert.That(summary.SuccessCount, Is.EqualTo(0));
                Assert.That(summary.FailureCount, Is.EqualTo(0));
                Assert.That(summary.TotalRequests, Is.EqualTo(0));
                Assert.That(summary.AverageResponseTimeMs, Is.EqualTo(0));
                Assert.That(summary.Errors, Is.Empty);
            });
        }
    }
}
using LoadTestFramework.Metrics;

namespace LoadTestFramework.Reporting
{
    public interface IReporter
    {
        void Report(MetricsSummary summary);
    }
}
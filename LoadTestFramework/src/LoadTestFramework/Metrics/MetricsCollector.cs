using System.Collections.Concurrent;

namespace LoadTestFramework.Metrics
{
    public class MetricsCollector
    {
        private readonly ConcurrentBag<double> _responseTimes = [];
        private readonly ConcurrentBag<string> _errors = [];
        private int _successCount = 0;
        private int _failureCount = 0;

        public void RecordResponse(TimeSpan duration, bool success, string? error = null)
        {
            _responseTimes.Add(duration.TotalMilliseconds);
            if (success)
                _successCount++;
            else
            {
                _failureCount++;
                if (!string.IsNullOrEmpty(error))
                    _errors.Add(error);
            }
        }

        public MetricsSummary GetSummary()
        {
            double avg = !_responseTimes.IsEmpty ? (double)_responseTimes.Sum() / _responseTimes.Count : 0;
            return new MetricsSummary
            {
                TotalRequests = _successCount + _failureCount,
                SuccessCount = _successCount,
                FailureCount = _failureCount,
                AverageResponseTimeMs = avg,
                Errors = [.. _errors]
            };
        }
    }
}

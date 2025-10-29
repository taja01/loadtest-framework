namespace LoadTestFramework.Configuration
{
    public class LoadTestConfig
    {
        public int Concurrency { get; set; }
        public int DurationSeconds { get; set; }
        public List<ScenarioConfig>? Scenarios { get; set; }
    }

    public class ScenarioConfig
    {
        public string? Name { get; set; }
        public List<StepConfig>? Steps { get; set; }
    }

    public class StepConfig
    {
        public RequestConfig? Request { get; set; }
        public List<ValidatorConfig>? Validators { get; set; }
    }

    public class RequestConfig
    {
        public string? Method { get; set; }
        public string? Url { get; set; }
        public Dictionary<string, string>? Headers { get; set; }
        public string? Body { get; set; }
    }

    public class ValidatorConfig
    {
        public string? Type { get; set; }
        public Dictionary<string, string>? Parameters { get; set; }
    }
}

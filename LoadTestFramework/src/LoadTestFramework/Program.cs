using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using LoadTestFramework;
using LoadTestFramework.Configuration;
using LoadTestFramework.Metrics;
using LoadTestFramework.Reporting;
using LoadTestFramework.Validators;

class Program
{
    static async Task Main(string[] args)
    {
        // 1. Setup DI and Logging
        var serviceCollection = new ServiceCollection();
        serviceCollection.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Information);
        });
        var serviceProvider = serviceCollection.BuildServiceProvider();
        var loggerFactory = serviceProvider.GetRequiredService<ILoggerFactory>();
        var logger = loggerFactory.CreateLogger<Program>();

        // 2. Load configuration
        string configPath = args.Length > 0 ? args[0] : "config/petstore.json";
        var config = await ConfigLoader.LoadAsync(configPath);

        // 3. Build scenarios from config
        var scenarios = new List<Scenario>();
        foreach (var scenarioConfig in config.Scenarios)
        {
            var steps = new List<Step>();
            foreach (var stepConfig in scenarioConfig.Steps)
            {
                // Build Validators
                var validators = new List<IValidator>();
                if (stepConfig.Validators != null)
                {
                    foreach (var validatorConfig in stepConfig.Validators)
                    {
                        validators.Add(ValidatorFactory.Create(validatorConfig, loggerFactory));
                    }
                }

                // Prepare headers and body
                var headers = stepConfig.Request.Headers;
                var body = stepConfig.Request.Body;

                steps.Add(new Step(
                    new HttpMethod(stepConfig.Request.Method),
                    stepConfig.Request.Url,
                    validators,
                    loggerFactory.CreateLogger<Step>(),
                    headers,
                    body
                ));
            }
            scenarios.Add(new Scenario(scenarioConfig.Name, steps));
        }

        // 4. Setup metrics and reporting
        var metricsCollector = new MetricsCollector();
        var reporter = new ConsoleReporter(loggerFactory.CreateLogger<ConsoleReporter>());

        // 5. Create and run the load test job
        var job = new LoadTestJob(
            config.Concurrency,
            TimeSpan.FromSeconds(config.DurationSeconds),
            scenarios,
            metricsCollector,
            loggerFactory.CreateLogger<LoadTestJob>()
        );

        await job.RunAsync();

        // 6. Report results
        var summary = metricsCollector.GetSummary();
        reporter.Report(summary);

        logger.LogInformation("Load test finished.");
    }
}
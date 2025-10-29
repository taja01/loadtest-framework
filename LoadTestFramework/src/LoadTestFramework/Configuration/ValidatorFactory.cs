using LoadTestFramework.Validators;
using Microsoft.Extensions.Logging;

namespace LoadTestFramework.Configuration
{
    public static class ValidatorFactory
    {
        public static IValidator Create(ValidatorConfig config, ILoggerFactory loggerFactory)
        {
            return config.Type switch
            {
                "StatusCode" => new StatusCodeValidator(
                                        int.Parse(config.Parameters["Expected"]),
                                        loggerFactory.CreateLogger<StatusCodeValidator>()),
                "BodyContains" => new BodyContentValidator(
                                        config.Parameters["Expected"],
                                        loggerFactory.CreateLogger<BodyContentValidator>()),
                "Header" => new HeaderValidator(
                                        loggerFactory.CreateLogger<HeaderValidator>(),
                                        config.Parameters["HeaderName"],
                                        config.Parameters.TryGetValue("ExpectedValue", out string? value) ? value : null
                                        ),
                "JsonField" => new JsonFieldValidator(
                                        config.Parameters["FieldName"],
                                        config.Parameters["ExpectedValue"],
                                        loggerFactory.CreateLogger<JsonFieldValidator>()),
                _ => throw new NotSupportedException($"Validator type '{config.Type}' is not supported."),
            };
        }
    }
}

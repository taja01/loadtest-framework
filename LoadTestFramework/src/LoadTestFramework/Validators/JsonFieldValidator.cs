using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace LoadTestFramework.Validators
{
    public class JsonFieldValidator(string fieldName, string expectedValue, ILogger<JsonFieldValidator> logger) : IValidator
    {
        public async Task<bool> ValidateAsync(HttpResponseMessage response)
        {
            var body = await response.Content.ReadAsStringAsync();
            try
            {
                using var doc = JsonDocument.Parse(body);
                if (doc.RootElement.TryGetProperty(fieldName, out var value))
                {
                    var isValid = value.ToString() == expectedValue;
                    if (!isValid)
                    {
                        logger.LogWarning("JSON field {fieldName} does not match expected value: {expectedValue}", fieldName, expectedValue);
                    }
                    return isValid;
                }
                else
                {
                    logger.LogWarning("JSON field not found: {fieldName}", fieldName);
                    return false;
                }
            }
            catch (JsonException)
            {
                logger.LogError("Response is not valid JSON.");
                return false;
            }
        }
    }
}

using Microsoft.Extensions.Logging;

namespace LoadTestFramework.Validators
{
    public class StatusCodeValidator(int expectedStatusCode, ILogger<StatusCodeValidator> logger) : IValidator
    {
        public Task<bool> ValidateAsync(HttpResponseMessage response)
        {
            var isValid = (int)response.StatusCode == expectedStatusCode;
            if (!isValid)
            {
                logger.LogWarning("Expected status {Expected}, got {Actual}", expectedStatusCode, (int)response.StatusCode);
            }
            return Task.FromResult(isValid);
        }
    }
}

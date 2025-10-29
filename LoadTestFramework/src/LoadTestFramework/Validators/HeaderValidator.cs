using Microsoft.Extensions.Logging;

namespace LoadTestFramework.Validators
{
    public class HeaderValidator(string headerName, ILogger<HeaderValidator> logger, string? expectedValue = null) : IValidator
    {
        public Task<bool> ValidateAsync(HttpResponseMessage response)
        {
            if (!response.Headers.Contains(headerName))
            {
                logger.LogWarning("Header not found: {headerName}", headerName);
                return Task.FromResult(false);
            }

            if (expectedValue != null)
            {
                var values = response.Headers.GetValues(headerName);
                var isValid = false;
                foreach (var value in values)
                {
                    if (value == expectedValue)
                    {
                        isValid = true;
                        break;
                    }
                }
                if (!isValid)
                {
                    logger.LogWarning("Header {headerName} does not match expected value: {expectedValue}", headerName, expectedValue);
                }
                return Task.FromResult(isValid);
            }

            return Task.FromResult(true);
        }
    }
}

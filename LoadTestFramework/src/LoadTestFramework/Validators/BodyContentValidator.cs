using Microsoft.Extensions.Logging;

namespace LoadTestFramework.Validators
{
    public class BodyContentValidator(string expectedContent, ILogger<BodyContentValidator> logger) : IValidator
    {
        public async Task<bool> ValidateAsync(HttpResponseMessage response)
        {
            var body = await response.Content.ReadAsStringAsync();
            var isValid = body.Contains(expectedContent);
            if (!isValid)
            {
                logger.LogWarning("Body does not contain expected content: {_expectedContent}", expectedContent);
            }
            return isValid;
        }
    }
}

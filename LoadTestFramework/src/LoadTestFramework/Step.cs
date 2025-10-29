using LoadTestFramework.Validators;
using Microsoft.Extensions.Logging;

namespace LoadTestFramework
{
    public class Step(HttpRequestMessage request, List<IValidator> validators, ILogger<Step> logger, HttpClient? httpClient = null)
    {
        public HttpRequestMessage Request { get; set; } = request;
        public List<IValidator> Validators { get; set; } = validators;

        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            var client = httpClient ?? new HttpClient();
            HttpResponseMessage? response = null;
            try
            {
                response = await client.SendAsync(Request, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Request failed: {ex.Message}", ex.Message);
                return;
            }

            foreach (var validator in Validators)
            {
                var isValid = await validator.ValidateAsync(response);
                if (!isValid)
                {
                    logger.LogWarning("Validation failed for step: {Request.RequestUri}", Request.RequestUri);
                }
            }
        }
    }
}

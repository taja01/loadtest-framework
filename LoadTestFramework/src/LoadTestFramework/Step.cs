using LoadTestFramework.Validators;
using Microsoft.Extensions.Logging;

namespace LoadTestFramework
{
    public class Step
    {
        private readonly HttpMethod _method;
        private readonly string _url;
        private readonly Dictionary<string, string>? _headers;
        private readonly string? _body;
        private readonly List<IValidator> _validators;
        private readonly ILogger<Step> _logger;
        private readonly HttpClient? _httpClient;

        public Step(HttpMethod method, string url, List<IValidator> validators, ILogger<Step> logger, Dictionary<string, string>? headers = null, string? body = null, HttpClient? httpClient = null)
        {
            _method = method;
            _url = url;
            _headers = headers;
            _body = body;
            _validators = validators;
            _logger = logger;
            _httpClient = httpClient;
        }

        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            using var client = _httpClient ?? new HttpClient();
            using var request = new HttpRequestMessage(_method, _url);

            if (_headers != null)
            {
                foreach (var header in _headers)
                    request.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
            if (_body != null)
                request.Content = new StringContent(_body);

            HttpResponseMessage? response = null;
            try
            {
                response = await client.SendAsync(request, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Request failed: {ex.Message}", ex.Message);
                return;
            }

            foreach (var validator in _validators)
            {
                var isValid = await validator.ValidateAsync(response);
                if (!isValid)
                {
                    _logger.LogWarning("Validation failed for step: {RequestUri}", request.RequestUri);
                }
            }
        }
    }
}

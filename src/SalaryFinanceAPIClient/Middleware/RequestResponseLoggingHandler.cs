using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace SalaryFinanceAPIClient.Middleware;

public class RequestResponseLoggingHandler : DelegatingHandler
{
    private readonly ILogger<RequestResponseLoggingHandler> _logger;

    public RequestResponseLoggingHandler(ILogger<RequestResponseLoggingHandler> logger)
    {
        _logger = logger;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        _logger.LogDebug("Sending {Method} request to {Uri}", request.Method, request.RequestUri);

        var stopwatch = Stopwatch.StartNew();
        var response = await base.SendAsync(request, cancellationToken);
        stopwatch.Stop();

        _logger.LogDebug(
            "Received {StatusCode} from {Uri} in {ElapsedMs}ms",
            (int)response.StatusCode, request.RequestUri, stopwatch.ElapsedMilliseconds);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning(
                "Non-success response {StatusCode} from {Uri}",
                (int)response.StatusCode, request.RequestUri);
        }

        return response;
    }
}

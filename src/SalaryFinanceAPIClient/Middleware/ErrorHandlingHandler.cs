using System.Text.Json;
using SalaryFinanceAPIClient.Exceptions;

namespace SalaryFinanceAPIClient.Middleware;

public class ErrorHandlingHandler : DelegatingHandler
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var response = await base.SendAsync(request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            ProblemDetailsResponse? problemDetails = null;
            try
            {
                problemDetails = JsonSerializer.Deserialize<ProblemDetailsResponse>(responseBody, _jsonOptions);
            }
            catch (JsonException) { }

            throw new SalaryFinanceAPIException(
                statusCode: response.StatusCode,
                title: problemDetails?.Title,
                detail: problemDetails?.Detail,
                problemType: problemDetails?.Type,
                instance: problemDetails?.Instance,
                traceId: problemDetails?.TraceId,
                responseBody: responseBody);
        }

        return response;
    }
}

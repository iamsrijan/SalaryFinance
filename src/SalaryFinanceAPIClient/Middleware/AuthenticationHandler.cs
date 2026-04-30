using System.Net.Http.Headers;

namespace SalaryFinanceAPIClient.Middleware;

public class AuthenticationHandler : DelegatingHandler
{
    private readonly Func<Task<string?>> _tokenProvider;

    public AuthenticationHandler(Func<Task<string?>> tokenProvider)
    {
        _tokenProvider = tokenProvider;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var token = await _tokenProvider();

        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}

using SalaryFinanceAPIClient.Middleware;
using Microsoft.Extensions.DependencyInjection;

namespace SalaryFinanceAPIClient.Extensions;

public static class ServiceCollectionExtensions
{
    public static IHttpClientBuilder AddSalaryFinanceAPIClient(
        this IServiceCollection services,
        string baseUrl,
        Func<Task<string?>>? tokenProvider = null)
    {
        services.AddTransient<ErrorHandlingHandler>();
        services.AddTransient<RequestResponseLoggingHandler>();

        if (tokenProvider != null)
        {
            services.AddTransient(_ => new AuthenticationHandler(tokenProvider));
        }

        var builder = services.AddHttpClient<ISalaryFinanceAPIClient, SalaryFinanceAPIClientWrapper>(client =>
        {
            client.BaseAddress = new Uri(baseUrl);
            client.DefaultRequestHeaders.Add("Accept", "application/json");
        });

        if (tokenProvider != null)
        {
            builder.AddHttpMessageHandler<AuthenticationHandler>();
        }

        builder.AddHttpMessageHandler<RequestResponseLoggingHandler>();
        builder.AddHttpMessageHandler<ErrorHandlingHandler>();

        return builder;
    }
}

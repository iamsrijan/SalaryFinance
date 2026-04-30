using System.Net;

namespace SalaryFinanceAPIClient.Exceptions;

public class SalaryFinanceAPIException : Exception
{
    public HttpStatusCode StatusCode { get; }
    public string? Title { get; }
    public string? Detail { get; }
    public string? ProblemType { get; }
    public string? Instance { get; }
    public string? TraceId { get; }
    public string? ResponseBody { get; }

    public SalaryFinanceAPIException(
        HttpStatusCode statusCode,
        string? title,
        string? detail,
        string? problemType = null,
        string? instance = null,
        string? traceId = null,
        string? responseBody = null,
        Exception? innerException = null)
        : base(FormatMessage(statusCode, title, detail), innerException)
    {
        StatusCode = statusCode;
        Title = title;
        Detail = detail;
        ProblemType = problemType;
        Instance = instance;
        TraceId = traceId;
        ResponseBody = responseBody;
    }

    private static string FormatMessage(HttpStatusCode statusCode, string? title, string? detail)
    {
        var message = $"API request failed with status {(int)statusCode} ({statusCode})";
        if (!string.IsNullOrEmpty(title))
            message += $": {title}";
        if (!string.IsNullOrEmpty(detail))
            message += $" - {detail}";
        return message;
    }
}

using System.Text.Json.Serialization;
using SalaryFinanceAPIClient.Exceptions;

namespace SalaryFinanceAPIClient.Serialization;

[JsonSerializable(typeof(ProblemDetailsResponse))]
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
public partial class ClientJsonSerializerContext : JsonSerializerContext
{
}

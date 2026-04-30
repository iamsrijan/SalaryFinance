using System.Text.Json.Serialization;
using Contoso.Product.Api.Models.Domain;
using Contoso.Product.Api.Models.Requests;
using Contoso.Product.Api.Models.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Contoso.Product.Api.Serialization;

[JsonSerializable(typeof(Order))]
[JsonSerializable(typeof(Customer))]
[JsonSerializable(typeof(Address))]
[JsonSerializable(typeof(OrderItem))]
[JsonSerializable(typeof(List<OrderItem>))]
[JsonSerializable(typeof(Product))]
[JsonSerializable(typeof(CreateOrderRequest))]
[JsonSerializable(typeof(UpdateOrderStatusRequest))]
[JsonSerializable(typeof(CreateProductRequest))]
[JsonSerializable(typeof(OrderResponse))]
[JsonSerializable(typeof(List<OrderResponse>))]
[JsonSerializable(typeof(ProductResponse))]
[JsonSerializable(typeof(List<ProductResponse>))]
[JsonSerializable(typeof(GenericWrapper<OrderResponse>))]
[JsonSerializable(typeof(GenericWrapper<ProductResponse>))]
[JsonSerializable(typeof(PagedResult<OrderResponse>))]
[JsonSerializable(typeof(PagedResult<ProductResponse>))]
[JsonSerializable(typeof(ProblemDetails))]
[JsonSerializable(typeof(ValidationProblemDetails))]
[JsonSerializable(typeof(Dictionary<string, string>))]
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    WriteIndented = false)]
public partial class AppJsonSerializerContext : JsonSerializerContext
{
}

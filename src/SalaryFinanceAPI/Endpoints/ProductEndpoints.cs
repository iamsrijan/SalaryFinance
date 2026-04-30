using Contoso.Product.Api.Models.Domain;
using Contoso.Product.Api.Models.Requests;
using Contoso.Product.Api.Models.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Contoso.Product.Api.Endpoints;

public static class ProductEndpoints
{
    private static readonly List<Models.Domain.Product> _products = new()
    {
        new Models.Domain.Product
        {
            Id = 101,
            Name = "Wireless Mouse",
            Description = "Ergonomic wireless mouse with USB-C receiver.",
            Price = 29.99m,
            StockQuantity = 150,
            Category = "Electronics",
            Metadata = new() { ["color"] = "black", ["warranty"] = "2 years" }
        },
        new Models.Domain.Product
        {
            Id = 102,
            Name = "USB-C Hub",
            Description = "7-in-1 USB-C hub with HDMI, SD card reader, and USB-A ports.",
            Price = 49.99m,
            StockQuantity = 75,
            Category = "Electronics",
            Metadata = new() { ["ports"] = "7", ["color"] = "silver" }
        },
        new Models.Domain.Product
        {
            Id = 103,
            Name = "Clean Code",
            Description = "A Handbook of Agile Software Craftsmanship by Robert C. Martin.",
            Price = 34.99m,
            StockQuantity = 200,
            Category = "Books",
            Metadata = new() { ["isbn"] = "978-0132350884", ["pages"] = "464" }
        }
    };

    private static int _nextId = 104;
    private static readonly object _lock = new();

    public static void MapProductEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/products").WithTags("Products");

        group.MapGet("/", GetAll)
            .WithName("GetAllProducts")
            .Produces<PagedResult<ProductResponse>>()
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapGet("/{id:int}", GetById)
            .WithName("GetProductById")
            .Produces<GenericWrapper<ProductResponse>>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/", Create)
            .WithName("CreateProduct")
            .Produces<ProductResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapGet("/search", Search)
            .WithName("SearchProducts")
            .Produces<List<ProductResponse>>();
    }

    private static IResult GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 25)
    {
        if (page < 1 || pageSize < 1)
        {
            return Results.Problem(
                detail: "Page and pageSize must be positive integers.",
                statusCode: StatusCodes.Status400BadRequest,
                title: "Bad Request");
        }

        var totalCount = _products.Count;
        var items = _products
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(MapToResponse)
            .ToList();

        return Results.Ok(new PagedResult<ProductResponse>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    private static IResult GetById(int id, HttpContext context)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product is null)
        {
            return Results.Problem(
                detail: $"Product with ID {id} was not found.",
                statusCode: StatusCodes.Status404NotFound,
                title: "Not Found");
        }

        return Results.Ok(new GenericWrapper<ProductResponse>
        {
            Data = MapToResponse(product),
            CorrelationId = context.TraceIdentifier
        });
    }

    private static IResult Create(CreateProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Results.Problem(
                detail: "Product name is required.",
                statusCode: StatusCodes.Status400BadRequest,
                title: "Validation Error");
        }

        if (request.Price <= 0)
        {
            return Results.Problem(
                detail: "Price must be greater than zero.",
                statusCode: StatusCodes.Status400BadRequest,
                title: "Validation Error");
        }

        Models.Domain.Product product;
        lock (_lock)
        {
            product = new Models.Domain.Product
            {
                Id = _nextId++,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                StockQuantity = request.StockQuantity,
                Category = request.Category,
                Metadata = request.Metadata
            };
            _products.Add(product);
        }

        var response = MapToResponse(product);
        return Results.Created($"/api/products/{product.Id}", response);
    }

    private static IResult Search([FromQuery] string? q, [FromQuery] string? category)
    {
        var results = _products.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(q))
            results = results.Where(p =>
                p.Name.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.Description.Contains(q, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(category))
            results = results.Where(p =>
                p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

        return Results.Ok(results.Select(MapToResponse).ToList());
    }

    private static ProductResponse MapToResponse(Models.Domain.Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        Price = p.Price,
        StockQuantity = p.StockQuantity,
        Category = p.Category,
        Metadata = p.Metadata
    };
}

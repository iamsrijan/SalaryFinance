using Contoso.Product.Api.Models.Domain;
using Contoso.Product.Api.Models.Requests;
using Contoso.Product.Api.Models.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Contoso.Product.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class OrdersController : ControllerBase
{
    private static readonly List<Order> _orders = new()
    {
        new Order
        {
            Id = 1,
            OrderDate = DateTimeOffset.UtcNow.AddDays(-2),
            Status = "Shipped",
            Customer = new Customer
            {
                Id = 1,
                FullName = "Alice Johnson",
                Email = "alice@example.com",
                LoyaltyTier = "Gold",
                ShippingAddress = new Address
                {
                    Street = "123 Elm St",
                    City = "Portland",
                    State = "OR",
                    ZipCode = "97201",
                    Country = "US"
                },
                BillingAddress = new Address
                {
                    Street = "123 Elm St",
                    City = "Portland",
                    State = "OR",
                    ZipCode = "97201",
                    Country = "US"
                }
            },
            Items = new List<OrderItem>
            {
                new() { ProductId = 101, ProductName = "Wireless Mouse", Quantity = 2, UnitPrice = 29.99m },
                new() { ProductId = 102, ProductName = "USB-C Hub", Quantity = 1, UnitPrice = 49.99m }
            },
            Notes = "Please gift-wrap."
        }
    };

    private static int _nextId = 2;
    private static readonly object _lock = new();

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<OrderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<PagedResult<OrderResponse>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 25)
    {
        if (page < 1 || pageSize < 1)
            return BadRequest(CreateProblemDetails(400, "Invalid pagination parameters."));

        var totalCount = _orders.Count;
        var items = _orders
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(OrderResponse.FromOrder)
            .ToList();

        return Ok(new PagedResult<OrderResponse>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(GenericWrapper<OrderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<GenericWrapper<OrderResponse>> GetById(int id)
    {
        var order = _orders.FirstOrDefault(o => o.Id == id);
        if (order is null)
            return NotFound(CreateProblemDetails(404, $"Order with ID {id} was not found."));

        return Ok(new GenericWrapper<OrderResponse>
        {
            Data = OrderResponse.FromOrder(order),
            CorrelationId = HttpContext.TraceIdentifier
        });
    }

    [HttpPost]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<OrderResponse> Create([FromBody] CreateOrderRequest request)
    {
        if (request.Items.Count == 0)
            return BadRequest(CreateProblemDetails(400, "Order must contain at least one item."));

        Order order;
        lock (_lock)
        {
            order = new Order
            {
                Id = _nextId++,
                OrderDate = DateTimeOffset.UtcNow,
                Status = "Pending",
                Customer = request.Customer,
                Items = request.Items,
                Notes = request.Notes
            };
            _orders.Add(order);
        }

        var response = OrderResponse.FromOrder(order);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, response);
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest request)
    {
        var order = _orders.FirstOrDefault(o => o.Id == id);
        if (order is null)
            return NotFound(CreateProblemDetails(404, $"Order with ID {id} was not found."));

        order.Status = request.Status;
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        lock (_lock)
        {
            var order = _orders.FirstOrDefault(o => o.Id == id);
            if (order is null)
                return NotFound(CreateProblemDetails(404, $"Order with ID {id} was not found."));

            _orders.Remove(order);
        }
        return NoContent();
    }

    private static ProblemDetails CreateProblemDetails(int status, string detail) => new()
    {
        Status = status,
        Title = status switch
        {
            400 => "Bad Request",
            404 => "Not Found",
            _ => "Error"
        },
        Detail = detail,
        Type = $"https://httpstatuses.com/{status}"
    };
}

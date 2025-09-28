using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using FlowerShop.Application.UseCases.Orders.CreateOrder;
using FlowerShop.Application.UseCases.Orders.CancelOrder;
using FlowerShop.Application.UseCases.Orders.UpdateStock;
using FlowerShop.Application.UseCases.Payments.RegisterPayment;
using FlowerShop.Application.Interfaces;

namespace FlowerShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IHubContext<OrderHub> _hubContext;

    public OrdersController(IMediator mediator, IUnitOfWork unitOfWork, IHubContext<OrderHub> hubContext)
    {
        _mediator = mediator;
        _unitOfWork = unitOfWork;
        _hubContext = hubContext;
    }

    [HttpPost]
    public async Task<ActionResult<CreateOrderResult>> CreateOrder(CreateOrderCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            
            // Notify connected clients about new order
            await _hubContext.Clients.Group("orders").SendAsync("OrderCreated", result);
            
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{orderId}/cancel")]
    public async Task<ActionResult<CancelOrderResult>> CancelOrder(int orderId, [FromBody] CancelOrderRequest request)
    {
        try
        {
            var command = new CancelOrderCommand
            {
                OrderId = orderId,
                Reason = request.Reason
            };

            var result = await _mediator.Send(command);
            
            // Notify connected clients about cancelled order
            await _hubContext.Clients.Group("orders").SendAsync("OrderCancelled", result);
            
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{orderId}/payments")]
    public async Task<ActionResult<RegisterPaymentResult>> RegisterPayment(int orderId, [FromBody] RegisterPaymentRequest request)
    {
        try
        {
            var command = new RegisterPaymentCommand
            {
                OrderId = orderId,
                Amount = request.Amount,
                Method = request.Method,
                TransactionId = request.TransactionId,
                Notes = request.Notes
            };

            var result = await _mediator.Send(command);
            
            // Notify connected clients about payment
            await _hubContext.Clients.Group("orders").SendAsync("PaymentRegistered", result);
            
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrders()
    {
        var orders = await _unitOfWork.Orders.GetAllAsync();
        var orderDtos = orders.Select(o => new OrderDto
        {
            Id = o.Id,
            OrderNumber = o.OrderNumber,
            CustomerId = o.CustomerId,
            Status = o.Status.ToString(),
            Total = o.Total,
            CreatedAt = o.CreatedAt
        });

        return Ok(orderDtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDetailDto>> GetOrder(int id)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id);
        if (order == null)
            return NotFound();

        var orderDetail = new OrderDetailDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            CustomerId = order.CustomerId,
            Status = order.Status.ToString(),
            SubTotal = order.SubTotal,
            Tax = order.Tax,
            Discount = order.Discount,
            Total = order.Total,
            Notes = order.Notes,
            DeliveryAddress = order.DeliveryAddress,
            DeliveryDate = order.DeliveryDate,
            DeliveryTime = order.DeliveryTime,
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt,
            Items = order.OrderItems.Select(oi => new OrderItemDto
            {
                ProductId = oi.ProductId,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice,
                TotalPrice = oi.TotalPrice,
                Notes = oi.Notes
            }).ToList(),
            Payments = order.Payments.Select(p => new PaymentDto
            {
                Id = p.Id,
                Amount = p.Amount,
                Method = p.Method.ToString(),
                Status = p.Status.ToString(),
                TransactionId = p.TransactionId,
                CreatedAt = p.CreatedAt
            }).ToList()
        };

        return Ok(orderDetail);
    }
}

public record CancelOrderRequest(string? Reason);
public record RegisterPaymentRequest(decimal Amount, string Method, string? TransactionId, string? Notes);

public record OrderDto
{
    public int Id { get; init; }
    public string OrderNumber { get; init; } = string.Empty;
    public int CustomerId { get; init; }
    public string Status { get; init; } = string.Empty;
    public decimal Total { get; init; }
    public DateTime CreatedAt { get; init; }
}

public record OrderDetailDto
{
    public int Id { get; init; }
    public string OrderNumber { get; init; } = string.Empty;
    public int CustomerId { get; init; }
    public string Status { get; init; } = string.Empty;
    public decimal SubTotal { get; init; }
    public decimal? Tax { get; init; }
    public decimal? Discount { get; init; }
    public decimal Total { get; init; }
    public string? Notes { get; init; }
    public string? DeliveryAddress { get; init; }
    public DateTime? DeliveryDate { get; init; }
    public DateTime? DeliveryTime { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
    public List<OrderItemDto> Items { get; init; } = new();
    public List<PaymentDto> Payments { get; init; } = new();
}

public record PaymentDto
{
    public int Id { get; init; }
    public decimal Amount { get; init; }
    public string Method { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string? TransactionId { get; init; }
    public DateTime CreatedAt { get; init; }
}

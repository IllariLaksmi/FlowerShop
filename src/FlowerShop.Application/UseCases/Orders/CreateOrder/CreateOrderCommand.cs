using MediatR;
using FlowerShop.Domain.Entities;

namespace FlowerShop.Application.UseCases.Orders.CreateOrder;

public record CreateOrderCommand : IRequest<CreateOrderResult>
{
    public int CustomerId { get; init; }
    public string? Notes { get; init; }
    public string? DeliveryAddress { get; init; }
    public DateTime? DeliveryDate { get; init; }
    public DateTime? DeliveryTime { get; init; }
    public string? ExternalOrderId { get; init; }
    public string? ExternalChannel { get; init; }
    public List<OrderItemDto> Items { get; init; } = new();
}

public record OrderItemDto
{
    public int ProductId { get; init; }
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
    public string? Notes { get; init; }
}

public record CreateOrderResult
{
    public int OrderId { get; init; }
    public string OrderNumber { get; init; } = string.Empty;
    public decimal Total { get; init; }
    public OrderStatus Status { get; init; }
}

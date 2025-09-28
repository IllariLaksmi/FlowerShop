using MediatR;
using FlowerShop.Domain.Entities;

namespace FlowerShop.Application.UseCases.Orders.CancelOrder;

public record CancelOrderCommand : IRequest<CancelOrderResult>
{
    public int OrderId { get; init; }
    public string? Reason { get; init; }
}

public record CancelOrderResult
{
    public int OrderId { get; init; }
    public string OrderNumber { get; init; } = string.Empty;
    public OrderStatus Status { get; init; }
    public bool StockRestored { get; init; }
}

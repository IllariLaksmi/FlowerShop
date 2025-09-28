using MediatR;
using FlowerShop.Application.Interfaces;
using FlowerShop.Domain.Entities;

namespace FlowerShop.Application.UseCases.Orders.CancelOrder;

public class CancelOrderHandler : IRequestHandler<CancelOrderCommand, CancelOrderResult>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMessagingService _messagingService;

    public CancelOrderHandler(IUnitOfWork unitOfWork, IMessagingService messagingService)
    {
        _unitOfWork = unitOfWork;
        _messagingService = messagingService;
    }

    public async Task<CancelOrderResult> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(request.OrderId);
        if (order == null)
            throw new ArgumentException("Order not found");

        if (!order.CanBeCancelled)
            throw new InvalidOperationException($"Order {order.OrderNumber} cannot be cancelled in current status {order.Status}");

        // Restore stock for all order items
        foreach (var item in order.OrderItems)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
            if (product != null)
            {
                product.UpdateStock(item.Quantity);
                await _unitOfWork.Products.UpdateAsync(product);
            }
        }

        // Update order status
        order.UpdateStatus(OrderStatus.Cancelled);
        await _unitOfWork.Orders.UpdateAsync(order);
        await _unitOfWork.SaveChangesAsync();

        // Publish order cancelled event
        await _messagingService.PublishAsync(new OrderCancelledEvent
        {
            OrderId = order.Id,
            OrderNumber = order.OrderNumber,
            CustomerId = order.CustomerId,
            Reason = request.Reason
        });

        return new CancelOrderResult
        {
            OrderId = order.Id,
            OrderNumber = order.OrderNumber,
            Status = order.Status,
            StockRestored = true
        };
    }
}

public record OrderCancelledEvent
{
    public int OrderId { get; init; }
    public string OrderNumber { get; init; } = string.Empty;
    public int CustomerId { get; init; }
    public string? Reason { get; init; }
}

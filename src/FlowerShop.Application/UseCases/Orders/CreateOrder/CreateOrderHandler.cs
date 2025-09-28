using MediatR;
using FlowerShop.Application.Interfaces;
using FlowerShop.Domain.Entities;

namespace FlowerShop.Application.UseCases.Orders.CreateOrder;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, CreateOrderResult>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMessagingService _messagingService;

    public CreateOrderHandler(IUnitOfWork unitOfWork, IMessagingService messagingService)
    {
        _unitOfWork = unitOfWork;
        _messagingService = messagingService;
    }

    public async Task<CreateOrderResult> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        // Validate customer exists
        var customer = await _unitOfWork.Customers.GetByIdAsync(request.CustomerId);
        if (customer == null)
            throw new ArgumentException("Customer not found");

        // Validate products and check stock
        var orderItems = new List<OrderItem>();
        decimal subtotal = 0;

        foreach (var itemDto in request.Items)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(itemDto.ProductId);
            if (product == null)
                throw new ArgumentException($"Product {itemDto.ProductId} not found");

            if (!product.CanBeOrdered)
                throw new InvalidOperationException($"Product {product.Name} is not available for ordering");

            if (product.Stock < itemDto.Quantity)
                throw new InvalidOperationException($"Insufficient stock for product {product.Name}");

            var orderItem = new OrderItem
            {
                ProductId = itemDto.ProductId,
                Quantity = itemDto.Quantity,
                UnitPrice = itemDto.UnitPrice,
                TotalPrice = itemDto.UnitPrice * itemDto.Quantity,
                Notes = itemDto.Notes
            };

            orderItems.Add(orderItem);
            subtotal += orderItem.TotalPrice;
        }

        // Create order
        var order = new Order
        {
            OrderNumber = GenerateOrderNumber(),
            CustomerId = request.CustomerId,
            Status = OrderStatus.Pending,
            SubTotal = subtotal,
            Total = subtotal, // No tax or discount for now
            Notes = request.Notes,
            DeliveryAddress = request.DeliveryAddress,
            DeliveryDate = request.DeliveryDate,
            DeliveryTime = request.DeliveryTime,
            ExternalOrderId = request.ExternalOrderId,
            ExternalChannel = request.ExternalChannel,
            OrderItems = orderItems
        };

        await _unitOfWork.Orders.AddAsync(order);
        await _unitOfWork.SaveChangesAsync();

        // Update stock
        foreach (var item in orderItems)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
            if (product != null)
            {
                product.UpdateStock(-item.Quantity);
                await _unitOfWork.Products.UpdateAsync(product);
            }
        }

        await _unitOfWork.SaveChangesAsync();

        // Publish order created event
        await _messagingService.PublishAsync(new OrderCreatedEvent
        {
            OrderId = order.Id,
            OrderNumber = order.OrderNumber,
            CustomerId = order.CustomerId,
            Total = order.Total,
            ExternalChannel = order.ExternalChannel
        });

        return new CreateOrderResult
        {
            OrderId = order.Id,
            OrderNumber = order.OrderNumber,
            Total = order.Total,
            Status = order.Status
        };
    }

    private static string GenerateOrderNumber()
    {
        return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
    }
}

public record OrderCreatedEvent
{
    public int OrderId { get; init; }
    public string OrderNumber { get; init; } = string.Empty;
    public int CustomerId { get; init; }
    public decimal Total { get; init; }
    public string? ExternalChannel { get; init; }
}

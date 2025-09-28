using MediatR;
using FlowerShop.Application.Interfaces;

namespace FlowerShop.Application.UseCases.Orders.UpdateStock;

public class UpdateStockHandler : IRequestHandler<UpdateStockCommand, UpdateStockResult>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMessagingService _messagingService;

    public UpdateStockHandler(IUnitOfWork unitOfWork, IMessagingService messagingService)
    {
        _unitOfWork = unitOfWork;
        _messagingService = messagingService;
    }

    public async Task<UpdateStockResult> Handle(UpdateStockCommand request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(request.ProductId);
        if (product == null)
            throw new ArgumentException("Product not found");

        var previousStock = product.Stock;
        product.SetStock(request.Quantity);

        await _unitOfWork.Products.UpdateAsync(product);
        await _unitOfWork.SaveChangesAsync();

        // Publish stock updated event
        await _messagingService.PublishAsync(new StockUpdatedEvent
        {
            ProductId = product.Id,
            ProductName = product.Name,
            PreviousStock = previousStock,
            NewStock = product.Stock,
            IsLowStock = product.IsLowStock,
            IsOutOfStock = !product.IsInStock
        });

        return new UpdateStockResult
        {
            ProductId = product.Id,
            NewStock = product.Stock,
            IsLowStock = product.IsLowStock,
            IsOutOfStock = !product.IsInStock
        };
    }
}

public record StockUpdatedEvent
{
    public int ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public int PreviousStock { get; init; }
    public int NewStock { get; init; }
    public bool IsLowStock { get; init; }
    public bool IsOutOfStock { get; init; }
}

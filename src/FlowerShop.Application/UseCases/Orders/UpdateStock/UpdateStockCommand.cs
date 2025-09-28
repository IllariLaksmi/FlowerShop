using MediatR;

namespace FlowerShop.Application.UseCases.Orders.UpdateStock;

public record UpdateStockCommand : IRequest<UpdateStockResult>
{
    public int ProductId { get; init; }
    public int Quantity { get; init; }
    public string? Notes { get; init; }
}

public record UpdateStockResult
{
    public int ProductId { get; init; }
    public int NewStock { get; init; }
    public bool IsLowStock { get; init; }
    public bool IsOutOfStock { get; init; }
}

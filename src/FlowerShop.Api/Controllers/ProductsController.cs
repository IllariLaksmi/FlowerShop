using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using FlowerShop.Application.UseCases.Orders.UpdateStock;
using FlowerShop.Application.Interfaces;

namespace FlowerShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMediator _mediator;

    public ProductsController(IUnitOfWork unitOfWork, IMediator mediator)
    {
        _unitOfWork = unitOfWork;
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
    {
        var products = await _unitOfWork.Products.GetAllAsync();
        var productDtos = products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            SKU = p.SKU,
            Price = p.Price,
            Cost = p.Cost,
            Stock = p.Stock,
            MinStock = p.MinStock,
            MaxStock = p.MaxStock,
            Type = p.Type.ToString(),
            CategoryId = p.CategoryId,
            IsActive = p.IsActive,
            ExpirationDate = p.ExpirationDate,
            ImageUrl = p.ImageUrl,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt,
            IsInStock = p.IsInStock,
            IsLowStock = p.IsLowStock,
            IsExpired = p.IsExpired,
            CanBeOrdered = p.CanBeOrdered
        });

        return Ok(productDtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
            return NotFound();

        var productDto = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            SKU = product.SKU,
            Price = product.Price,
            Cost = product.Cost,
            Stock = product.Stock,
            MinStock = product.MinStock,
            MaxStock = product.MaxStock,
            Type = product.Type.ToString(),
            CategoryId = product.CategoryId,
            IsActive = product.IsActive,
            ExpirationDate = product.ExpirationDate,
            ImageUrl = product.ImageUrl,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt,
            IsInStock = product.IsInStock,
            IsLowStock = product.IsLowStock,
            IsExpired = product.IsExpired,
            CanBeOrdered = product.CanBeOrdered
        };

        return Ok(productDto);
    }

    [HttpPost("{id}/update-stock")]
    public async Task<ActionResult<UpdateStockResult>> UpdateStock(int id, [FromBody] UpdateStockRequest request)
    {
        try
        {
            var command = new UpdateStockCommand
            {
                ProductId = id,
                Quantity = request.Quantity,
                Notes = request.Notes
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> CreateProduct([FromBody] CreateProductRequest request)
    {
        try
        {
            var product = new Domain.Entities.Product
            {
                Name = request.Name,
                Description = request.Description,
                SKU = request.SKU,
                Price = request.Price,
                Cost = request.Cost,
                Stock = request.Stock,
                MinStock = request.MinStock,
                MaxStock = request.MaxStock,
                Type = request.Type,
                CategoryId = request.CategoryId,
                IsActive = request.IsActive,
                ExpirationDate = request.ExpirationDate,
                ImageUrl = request.ImageUrl
            };

            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            var productDto = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                SKU = product.SKU,
                Price = product.Price,
                Cost = product.Cost,
                Stock = product.Stock,
                MinStock = product.MinStock,
                MaxStock = product.MaxStock,
                Type = product.Type.ToString(),
                CategoryId = product.CategoryId,
                IsActive = product.IsActive,
                ExpirationDate = product.ExpirationDate,
                ImageUrl = product.ImageUrl,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt,
                IsInStock = product.IsInStock,
                IsLowStock = product.IsLowStock,
                IsExpired = product.IsExpired,
                CanBeOrdered = product.CanBeOrdered
            };

            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, productDto);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

public record UpdateStockRequest(int Quantity, string? Notes);
public record CreateProductRequest(
    string Name,
    string? Description,
    string SKU,
    decimal Price,
    decimal? Cost,
    int Stock,
    int? MinStock,
    int? MaxStock,
    Domain.Entities.ProductType Type,
    int CategoryId,
    bool IsActive,
    DateTime? ExpirationDate,
    string? ImageUrl
);

public record ProductDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string SKU { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public decimal? Cost { get; init; }
    public int Stock { get; init; }
    public int? MinStock { get; init; }
    public int? MaxStock { get; init; }
    public string Type { get; init; } = string.Empty;
    public int CategoryId { get; init; }
    public bool IsActive { get; init; }
    public DateTime? ExpirationDate { get; init; }
    public string? ImageUrl { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
    public bool IsInStock { get; init; }
    public bool IsLowStock { get; init; }
    public bool IsExpired { get; init; }
    public bool CanBeOrdered { get; init; }
}

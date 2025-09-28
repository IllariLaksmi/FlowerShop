using System.ComponentModel.DataAnnotations;

namespace FlowerShop.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    [Required]
    [StringLength(50)]
    public string SKU { get; set; } = string.Empty;
    
    [Required]
    public decimal Price { get; set; }
    
    public decimal? Cost { get; set; }
    
    public int Stock { get; set; }
    
    public int? MinStock { get; set; }
    
    public int? MaxStock { get; set; }
    
    [Required]
    public ProductType Type { get; set; }
    
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    
    public bool IsActive { get; set; } = true;
    
    public DateTime? ExpirationDate { get; set; }
    
    [StringLength(500)]
    public string? ImageUrl { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    
    // Business rules
    public bool IsInStock => Stock > 0;
    
    public bool IsLowStock => MinStock.HasValue && Stock <= MinStock.Value;
    
    public bool IsExpired => ExpirationDate.HasValue && ExpirationDate.Value < DateTime.UtcNow;
    
    public bool CanBeOrdered => IsActive && IsInStock && !IsExpired;
    
    public void UpdateStock(int quantity)
    {
        if (Stock + quantity < 0)
            throw new InvalidOperationException("Insufficient stock");
            
        Stock += quantity;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void SetStock(int quantity)
    {
        if (quantity < 0)
            throw new ArgumentException("Stock cannot be negative");
            
        Stock = quantity;
        UpdatedAt = DateTime.UtcNow;
    }
}

public enum ProductType
{
    Flower,
    Plant,
    Pot,
    Accessory,
    Gift,
    Beverage,
    Other
}

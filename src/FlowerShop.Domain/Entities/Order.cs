using System.ComponentModel.DataAnnotations;

namespace FlowerShop.Domain.Entities;

public class Order
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(50)]
    public string OrderNumber { get; set; } = string.Empty;
    
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    
    [Required]
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    
    [Required]
    public decimal SubTotal { get; set; }
    
    public decimal? Tax { get; set; }
    
    public decimal? Discount { get; set; }
    
    [Required]
    public decimal Total { get; set; }
    
    [StringLength(500)]
    public string? Notes { get; set; }
    
    [StringLength(200)]
    public string? DeliveryAddress { get; set; }
    
    public DateTime? DeliveryDate { get; set; }
    
    public DateTime? DeliveryTime { get; set; }
    
    [StringLength(50)]
    public string? ExternalOrderId { get; set; }
    
    [StringLength(50)]
    public string? ExternalChannel { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    
    // Business rules
    public bool CanBeCancelled => Status == OrderStatus.Pending || Status == OrderStatus.Confirmed;
    
    public bool CanBeCompleted => Status == OrderStatus.Confirmed && Payments.Any(p => p.Status == PaymentStatus.Completed);
    
    public decimal RemainingAmount => Total - Payments.Where(p => p.Status == PaymentStatus.Completed).Sum(p => p.Amount);
    
    public void UpdateStatus(OrderStatus newStatus)
    {
        if (!CanTransitionTo(newStatus))
            throw new InvalidOperationException($"Cannot transition from {Status} to {newStatus}");
            
        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;
    }
    
    private bool CanTransitionTo(OrderStatus newStatus)
    {
        return Status switch
        {
            OrderStatus.Pending => newStatus == OrderStatus.Confirmed || newStatus == OrderStatus.Cancelled,
            OrderStatus.Confirmed => newStatus == OrderStatus.InProgress || newStatus == OrderStatus.Cancelled,
            OrderStatus.InProgress => newStatus == OrderStatus.Completed || newStatus == OrderStatus.Cancelled,
            OrderStatus.Completed => false,
            OrderStatus.Cancelled => false,
            _ => false
        };
    }
}

public enum OrderStatus
{
    Pending,
    Confirmed,
    InProgress,
    Completed,
    Cancelled
}

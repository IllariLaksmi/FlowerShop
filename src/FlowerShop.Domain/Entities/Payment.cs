using System.ComponentModel.DataAnnotations;

namespace FlowerShop.Domain.Entities;

public class Payment
{
    public int Id { get; set; }
    
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    
    [Required]
    public decimal Amount { get; set; }
    
    [Required]
    public PaymentMethod Method { get; set; }
    
    [Required]
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    
    [StringLength(100)]
    public string? TransactionId { get; set; }
    
    [StringLength(500)]
    public string? Notes { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? ProcessedAt { get; set; }
    
    // Business rules
    public bool CanBeRefunded => Status == PaymentStatus.Completed;
    
    public void UpdateStatus(PaymentStatus newStatus)
    {
        if (!CanTransitionTo(newStatus))
            throw new InvalidOperationException($"Cannot transition from {Status} to {newStatus}");
            
        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;
        
        if (newStatus == PaymentStatus.Completed)
            ProcessedAt = DateTime.UtcNow;
    }
    
    private bool CanTransitionTo(PaymentStatus newStatus)
    {
        return Status switch
        {
            PaymentStatus.Pending => newStatus == PaymentStatus.Completed || newStatus == PaymentStatus.Failed,
            PaymentStatus.Completed => newStatus == PaymentStatus.Refunded,
            PaymentStatus.Failed => newStatus == PaymentStatus.Pending,
            PaymentStatus.Refunded => false,
            _ => false
        };
    }
}

public enum PaymentMethod
{
    Cash,
    CreditCard,
    DebitCard,
    BankTransfer,
    DigitalWallet,
    Cryptocurrency
}

public enum PaymentStatus
{
    Pending,
    Completed,
    Failed,
    Refunded
}

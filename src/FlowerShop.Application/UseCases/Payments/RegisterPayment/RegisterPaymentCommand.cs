using MediatR;
using FlowerShop.Domain.Entities;

namespace FlowerShop.Application.UseCases.Payments.RegisterPayment;

public record RegisterPaymentCommand : IRequest<RegisterPaymentResult>
{
    public int OrderId { get; init; }
    public decimal Amount { get; init; }
    public PaymentMethod Method { get; init; }
    public string? TransactionId { get; init; }
    public string? Notes { get; init; }
}

public record RegisterPaymentResult
{
    public int PaymentId { get; init; }
    public decimal Amount { get; init; }
    public PaymentStatus Status { get; init; }
    public decimal RemainingAmount { get; init; }
    public bool IsOrderFullyPaid { get; init; }
}

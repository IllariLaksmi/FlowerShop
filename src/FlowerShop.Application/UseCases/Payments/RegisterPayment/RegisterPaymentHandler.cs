using MediatR;
using FlowerShop.Application.Interfaces;
using FlowerShop.Domain.Entities;

namespace FlowerShop.Application.UseCases.Payments.RegisterPayment;

public class RegisterPaymentHandler : IRequestHandler<RegisterPaymentCommand, RegisterPaymentResult>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMessagingService _messagingService;

    public RegisterPaymentHandler(IUnitOfWork unitOfWork, IMessagingService messagingService)
    {
        _unitOfWork = unitOfWork;
        _messagingService = messagingService;
    }

    public async Task<RegisterPaymentResult> Handle(RegisterPaymentCommand request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(request.OrderId);
        if (order == null)
            throw new ArgumentException("Order not found");

        if (order.Status == OrderStatus.Cancelled)
            throw new InvalidOperationException("Cannot register payment for cancelled order");

        var payment = new Payment
        {
            OrderId = request.OrderId,
            Amount = request.Amount,
            Method = request.Method,
            Status = PaymentStatus.Pending,
            TransactionId = request.TransactionId,
            Notes = request.Notes
        };

        await _unitOfWork.Payments.AddAsync(payment);
        await _unitOfWork.SaveChangesAsync();

        // Publish payment registered event
        await _messagingService.PublishAsync(new PaymentRegisteredEvent
        {
            PaymentId = payment.Id,
            OrderId = order.Id,
            Amount = payment.Amount,
            Method = payment.Method,
            OrderNumber = order.OrderNumber
        });

        return new RegisterPaymentResult
        {
            PaymentId = payment.Id,
            Amount = payment.Amount,
            Status = payment.Status,
            RemainingAmount = order.RemainingAmount,
            IsOrderFullyPaid = order.RemainingAmount <= 0
        };
    }
}

public record PaymentRegisteredEvent
{
    public int PaymentId { get; init; }
    public int OrderId { get; init; }
    public decimal Amount { get; init; }
    public PaymentMethod Method { get; init; }
    public string OrderNumber { get; init; } = string.Empty;
}

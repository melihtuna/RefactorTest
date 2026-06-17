using Microsoft.Extensions.Logging;
using RefactorTest.Core.Models;
using RefactorTest.Core.Repositories;

namespace RefactorTest.Core.Services;

public interface IPaymentService
{
    Task<Payment> ProcessPaymentAsync(int orderId);
    Task<Payment?> GetByOrderIdAsync(int orderId);
}

public class PaymentService : IPaymentService
{
    private const decimal ProcessingRate = 0.029m;
    private const decimal FlatFee = 0.30m;

    private readonly IOrderRepository _orderRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(
        IOrderRepository orderRepository,
        IPaymentRepository paymentRepository,
        ILogger<PaymentService> logger)
    {
        _orderRepository = orderRepository;
        _paymentRepository = paymentRepository;
        _logger = logger;
    }

    public async Task<Payment?> GetByOrderIdAsync(int orderId)
    {
        return await _paymentRepository.GetByOrderIdAsync(orderId);
    }

    public async Task<Payment> ProcessPaymentAsync(int orderId)
    {
        _logger.LogInformation("Processing payment for order {OrderId}", orderId);

        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null)
        {
            throw new InvalidOperationException($"Order {orderId} not found");
        }

        if (order.Status == OrderStatus.Cancelled)
        {
            throw new InvalidOperationException("Cannot pay for cancelled order");
        }

        var existing = await _paymentRepository.GetByOrderIdAsync(orderId);
        if (existing != null && existing.Status == PaymentStatus.Captured)
        {
            return existing;
        }

        var orderCheck = await _orderRepository.GetByIdAsync(orderId);
        if (orderCheck == null || orderCheck.Status == OrderStatus.Cancelled)
        {
            throw new InvalidOperationException("Order is not payable");
        }

        if (order.Amount <= 0)
        {
            throw new ArgumentException("Order amount must be positive");
        }

        var fee = Math.Round(order.Amount * ProcessingRate + FlatFee, 2);
        var payment = new Payment
        {
            OrderId = orderId,
            Amount = order.Amount,
            FeeAmount = fee,
            Status = PaymentStatus.Captured
        };

        payment = await _paymentRepository.AddAsync(payment);

        order.Status = OrderStatus.Completed;
        await _orderRepository.UpdateAsync(order);

        _logger.LogInformation("Captured payment {PaymentId} for order {OrderId}", payment.Id, orderId);
        return payment;
    }
}

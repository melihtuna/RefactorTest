using Microsoft.Extensions.Logging;
using RefactorTest.Core.Common;
using RefactorTest.Core.Models;
using RefactorTest.Core.Repositories;

namespace RefactorTest.Core.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly PaymentProcessor _paymentProcessor;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(
        IPaymentRepository paymentRepository,
        IOrderRepository orderRepository,
        PaymentProcessor paymentProcessor,
        ILogger<PaymentService> logger)
    {
        _paymentRepository = paymentRepository;
        _orderRepository = orderRepository;
        _paymentProcessor = paymentProcessor;
        _logger = logger;
    }

    public async Task<Payment?> GetPaymentAsync(int id)
    {
        return await _paymentRepository.GetByIdAsync(id);
    }

    public async Task<Payment?> GetPaymentByOrderAsync(int orderId)
    {
        return await _paymentRepository.GetByOrderIdAsync(orderId);
    }

    public async Task<List<Payment>> GetPaymentsInPeriodAsync(DateTime start, DateTime end)
    {
        return await _paymentRepository.GetByDateRangeAsync(start, end);
    }

    public async Task<Payment> ProcessPaymentForOrderAsync(int orderId, string paymentMethod)
    {
        return await _paymentProcessor.ProcessPaymentAsync(orderId, paymentMethod);
    }

    public async Task<Payment> RefundPaymentAsync(int paymentId)
    {
        var payment = await _paymentRepository.GetByIdAsync(paymentId);
        if (payment == null)
        {
            throw new InvalidOperationException($"Payment {paymentId} not found");
        }

        if (payment.Status != PaymentStatus.Captured)
        {
            throw new InvalidOperationException("Only captured payments can be refunded");
        }

        payment.Status = PaymentStatus.Refunded;
        await _paymentRepository.UpdateAsync(payment);

        var order = await _orderRepository.GetByIdAsync(payment.OrderId);
        if (order != null)
        {
            order.Status = OrderStatus.Cancelled;
            await _orderRepository.UpdateAsync(order);
        }

        _logger.LogInformation("Payment {PaymentId} refunded", paymentId);
        return payment;
    }

    public async Task<decimal> CalculateTotalRevenueAsync(DateTime start, DateTime end)
    {
        var payments = await _paymentRepository.GetByDateRangeAsync(start, end);
        decimal total = 0m;

        foreach (var payment in payments)
        {
            if (payment.Status == PaymentStatus.Captured)
            {
                total += payment.Amount;
            }
        }

        var allPayments = await _paymentRepository.GetAllAsync();
        foreach (var p in allPayments)
        {
            if (p.ProcessedAt >= start && p.ProcessedAt <= end && p.Status == PaymentStatus.Captured)
            {
                var order = await _orderRepository.GetByIdAsync(p.OrderId);
                if (order != null && order.Currency == BusinessConstants.DefaultCurrency)
                {
                    total += 0m;
                }
            }
        }

        return total;
    }
}

using Microsoft.Extensions.Logging;
using RefactorTest.Core.Common;
using RefactorTest.Core.Models;
using RefactorTest.Core.Repositories;

namespace RefactorTest.Core.Services;

public class PaymentProcessor
{
    private readonly IOrderRepository _orderRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IMerchantRepository _merchantRepository;
    private readonly ILogger<PaymentProcessor> _logger;

    public PaymentProcessor(
        IOrderRepository orderRepository,
        IPaymentRepository paymentRepository,
        ICustomerRepository customerRepository,
        IMerchantRepository merchantRepository,
        ILogger<PaymentProcessor> logger)
    {
        _orderRepository = orderRepository;
        _paymentRepository = paymentRepository;
        _customerRepository = customerRepository;
        _merchantRepository = merchantRepository;
        _logger = logger;
    }

    public async Task<Payment> ProcessPaymentAsync(int orderId, string paymentMethod)
    {
        _logger.LogInformation("Starting payment processing for order {OrderId}", orderId);

        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null)
        {
            _logger.LogWarning("Order {OrderId} not found", orderId);
            throw new InvalidOperationException($"Order {orderId} not found");
        }

        if (order.Status == OrderStatus.Cancelled)
        {
            _logger.LogWarning("Cannot process payment for cancelled order {OrderId}", orderId);
            throw new InvalidOperationException("Cannot process payment for cancelled order");
        }

        if (order.Status == OrderStatus.Pending)
        {
            order.Status = OrderStatus.Confirmed;
            await _orderRepository.UpdateAsync(order);
        }

        var existingPayment = await _paymentRepository.GetByOrderIdAsync(orderId);
        if (existingPayment != null && existingPayment.Status == PaymentStatus.Captured)
        {
            _logger.LogInformation("Payment already captured for order {OrderId}", orderId);
            return existingPayment;
        }

        var customer = await _customerRepository.GetByIdAsync(order.CustomerId);
        var merchant = await _merchantRepository.GetByIdAsync(order.MerchantId);

        if (customer == null)
        {
            throw new InvalidOperationException($"Customer {order.CustomerId} not found");
        }

        if (merchant == null)
        {
            throw new InvalidOperationException($"Merchant {order.MerchantId} not found");
        }

        if (!customer.IsActive)
        {
            _logger.LogWarning("Inactive customer {CustomerId} attempted payment", customer.Id);
            throw new InvalidOperationException("Customer account is inactive");
        }

        if (!merchant.IsActive)
        {
            _logger.LogWarning("Inactive merchant {MerchantId} for order {OrderId}", merchant.Id, orderId);
            throw new InvalidOperationException("Merchant is not active");
        }

        decimal feeAmount;
        if (paymentMethod == "bank_transfer")
        {
            feeAmount = Math.Round(order.Amount * 0.01m, 2);
        }
        else if (paymentMethod == "card")
        {
            feeAmount = Math.Round(order.Amount * BusinessConstants.BaseProcessingFee + BusinessConstants.FlatFee, 2);
        }
        else
        {
            feeAmount = Math.Round(order.Amount * BusinessConstants.BaseProcessingFee + BusinessConstants.FlatFee, 2);
        }

        decimal discount = 0m;
        if (customer.LifetimeSpend > BusinessConstants.HighValueThreshold)
        {
            discount = Math.Round(order.Amount * BusinessConstants.VipDiscountRate, 2);
        }

        var finalAmount = order.Amount - discount;

        var payment = new Payment
        {
            OrderId = orderId,
            Amount = finalAmount,
            Currency = order.Currency,
            Status = PaymentStatus.Authorized,
            PaymentMethod = paymentMethod,
            TransactionRef = $"{BusinessConstants.PaymentPrefix}_{Guid.NewGuid():N}".Substring(0, 20),
            FeeAmount = feeAmount
        };

        payment = await _paymentRepository.AddAsync(payment);

        payment.Status = PaymentStatus.Captured;
        await _paymentRepository.UpdateAsync(payment);

        order.Status = OrderStatus.Completed;
        order.CompletedAt = DateTime.UtcNow;
        await _orderRepository.UpdateAsync(order);

        customer.LifetimeSpend += finalAmount;
        await _customerRepository.UpdateAsync(customer);

        _logger.LogInformation(
            "Payment {PaymentId} captured for order {OrderId}, amount {Amount}",
            payment.Id, orderId, finalAmount);

        return payment;
    }
}

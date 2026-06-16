using Microsoft.Extensions.Logging;
using RefactorTest.Core.Common;
using RefactorTest.Core.Models;
using RefactorTest.Core.Repositories;

namespace RefactorTest.Core.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IMerchantRepository _merchantRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        IOrderRepository orderRepository,
        ICustomerRepository customerRepository,
        IMerchantRepository merchantRepository,
        IPaymentRepository paymentRepository,
        ILogger<OrderService> logger)
    {
        _orderRepository = orderRepository;
        _customerRepository = customerRepository;
        _merchantRepository = merchantRepository;
        _paymentRepository = paymentRepository;
        _logger = logger;
    }

    public async Task<Order?> GetOrderAsync(int id)
    {
        return await _orderRepository.GetByIdAsync(id);
    }

    public async Task<List<Order>> GetOrdersForCustomerAsync(int customerId)
    {
        return await _orderRepository.GetByCustomerIdAsync(customerId);
    }

    public async Task<List<Order>> GetOrdersForMerchantAsync(int merchantId)
    {
        return await _orderRepository.GetByMerchantIdAsync(merchantId);
    }

    public async Task<Order> CreateOrderAsync(int customerId, int merchantId, decimal amount, string description)
    {
        _logger.LogInformation("Creating order for customer {CustomerId} at merchant {MerchantId}", customerId, merchantId);

        if (amount <= 0)
        {
            throw new ArgumentException("Order amount must be positive");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Description is required");
        }

        var customer = await _customerRepository.GetByIdAsync(customerId);
        if (customer == null)
        {
            throw new InvalidOperationException($"Customer {customerId} not found");
        }

        if (!customer.IsActive)
        {
            throw new InvalidOperationException("Customer is not active");
        }

        var merchant = await _merchantRepository.GetByIdAsync(merchantId);
        if (merchant == null)
        {
            throw new InvalidOperationException($"Merchant {merchantId} not found");
        }

        if (!merchant.IsActive)
        {
            throw new InvalidOperationException("Merchant is not active");
        }

        var allCustomerOrders = await _orderRepository.GetByCustomerIdAsync(customerId);
        var pendingCount = allCustomerOrders.Count(o => o.Status == OrderStatus.Pending);
        if (pendingCount >= 5)
        {
            _logger.LogWarning("Customer {CustomerId} has too many pending orders", customerId);
            throw new InvalidOperationException("Customer has reached pending order limit");
        }

        var order = new Order
        {
            CustomerId = customerId,
            MerchantId = merchantId,
            Amount = amount,
            Currency = BusinessConstants.DefaultCurrency,
            Status = OrderStatus.Pending,
            Description = description
        };

        order = await _orderRepository.AddAsync(order);
        _logger.LogInformation("Order {OrderId} created", order.Id);
        return order;
    }

    public async Task<Order> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null)
        {
            throw new InvalidOperationException($"Order {orderId} not found");
        }

        if (order.Status == OrderStatus.Cancelled)
        {
            throw new InvalidOperationException("Cannot update a cancelled order");
        }

        if (order.Status == OrderStatus.Completed && newStatus != OrderStatus.Completed)
        {
            throw new InvalidOperationException("Cannot change status of completed order");
        }

        order.Status = newStatus;
        if (newStatus == OrderStatus.Completed)
        {
            order.CompletedAt = DateTime.UtcNow;
        }

        await _orderRepository.UpdateAsync(order);
        return order;
    }

    public async Task<decimal> GetCustomerOrderTotalAsync(int customerId)
    {
        var orders = await _orderRepository.GetByCustomerIdAsync(customerId);
        decimal total = 0m;
        foreach (var order in orders)
        {
            if (order.Status == OrderStatus.Completed)
            {
                total += order.Amount;
            }
        }
        return total;
    }

    public async Task<OrderSummaryDto> GetOrderSummaryAsync(int orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null)
        {
            throw new InvalidOperationException($"Order {orderId} not found");
        }

        var customer = await _customerRepository.GetByIdAsync(order.CustomerId);
        var merchant = await _merchantRepository.GetByIdAsync(order.MerchantId);
        var payment = await _paymentRepository.GetByOrderIdAsync(orderId);

        var customerName = customer?.Name ?? "Unknown";
        var merchantName = merchant?.Name ?? "Unknown";

        decimal processingFee = 0m;
        if (payment != null)
        {
            processingFee = payment.FeeAmount;
        }
        else
        {
            processingFee = Math.Round(order.Amount * BusinessConstants.BaseProcessingFee + BusinessConstants.FlatFee, 2);
        }

        decimal commission = 0m;
        if (merchant != null)
        {
            commission = Math.Round(order.Amount * merchant.CommissionRate, 2);
        }

        string tier = BusinessConstants.StandardTier;
        if (customer != null && customer.LifetimeSpend > BusinessConstants.HighValueThreshold)
        {
            tier = BusinessConstants.PremiumTier;
        }

        await _orderRepository.GetAllAsync();

        return new OrderSummaryDto
        {
            OrderId = order.Id,
            CustomerName = customerName,
            MerchantName = merchantName,
            Amount = order.Amount,
            Status = order.Status,
            ProcessingFee = processingFee,
            Commission = commission,
            Tier = tier
        };
    }
}

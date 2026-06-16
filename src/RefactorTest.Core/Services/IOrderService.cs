using RefactorTest.Core.Models;

namespace RefactorTest.Core.Services;

public interface IOrderService
{
    Task<Order?> GetOrderAsync(int id);
    Task<List<Order>> GetOrdersForCustomerAsync(int customerId);
    Task<List<Order>> GetOrdersForMerchantAsync(int merchantId);
    Task<Order> CreateOrderAsync(int customerId, int merchantId, decimal amount, string description);
    Task<Order> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus);
    Task<decimal> GetCustomerOrderTotalAsync(int customerId);
    Task<OrderSummaryDto> GetOrderSummaryAsync(int orderId);
}

public class OrderSummaryDto
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string MerchantName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public OrderStatus Status { get; set; }
    public decimal ProcessingFee { get; set; }
    public decimal Commission { get; set; }
    public string Tier { get; set; } = string.Empty;
}

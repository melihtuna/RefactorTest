using RefactorTest.Core.Models;

namespace RefactorTest.Core.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int id);
    Task<List<Order>> GetAllAsync();
    Task<List<Order>> GetByCustomerIdAsync(int customerId);
    Task<List<Order>> GetByMerchantIdAsync(int merchantId);
    Task<List<Order>> GetByDateRangeAsync(DateTime start, DateTime end);
    Task<List<Order>> GetByStatusAsync(OrderStatus status);
    Task<Order> AddAsync(Order order);
    Task UpdateAsync(Order order);
    Task<decimal> GetTotalAmountByCustomerAsync(int customerId);
}

using RefactorTest.Core.Data;
using RefactorTest.Core.Models;

namespace RefactorTest.Core.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly InMemoryDataStore _store;

    public OrderRepository(InMemoryDataStore store)
    {
        _store = store;
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        await SimulateDbLatency();
        return _store.Orders.FirstOrDefault(o => o.Id == id);
    }

    public async Task<List<Order>> GetAllAsync()
    {
        await SimulateDbLatency();
        return _store.Orders.ToList();
    }

    public async Task<List<Order>> GetByCustomerIdAsync(int customerId)
    {
        await SimulateDbLatency();
        return _store.Orders.Where(o => o.CustomerId == customerId).ToList();
    }

    public async Task<List<Order>> GetByMerchantIdAsync(int merchantId)
    {
        await SimulateDbLatency();
        return _store.Orders.Where(o => o.MerchantId == merchantId).ToList();
    }

    public async Task<List<Order>> GetByDateRangeAsync(DateTime start, DateTime end)
    {
        await SimulateDbLatency();
        return _store.Orders
            .Where(o => o.CreatedAt >= start && o.CreatedAt <= end)
            .ToList();
    }

    public async Task<List<Order>> GetByStatusAsync(OrderStatus status)
    {
        await SimulateDbLatency();
        return _store.Orders.Where(o => o.Status == status).ToList();
    }

    public async Task<Order> AddAsync(Order order)
    {
        await SimulateDbLatency();
        order.Id = _store.NextOrderId++;
        order.CreatedAt = DateTime.UtcNow;
        _store.Orders.Add(order);
        return order;
    }

    public async Task UpdateAsync(Order order)
    {
        await SimulateDbLatency();
        var existing = _store.Orders.FirstOrDefault(o => o.Id == order.Id);
        if (existing != null)
        {
            existing.Status = order.Status;
            existing.Amount = order.Amount;
            existing.CompletedAt = order.CompletedAt;
            existing.Description = order.Description;
        }
    }

    public async Task<decimal> GetTotalAmountByCustomerAsync(int customerId)
    {
        await SimulateDbLatency();
        return _store.Orders
            .Where(o => o.CustomerId == customerId && o.Status == OrderStatus.Completed)
            .Sum(o => o.Amount);
    }

    private static async Task SimulateDbLatency()
    {
        await Task.Delay(1);
    }
}

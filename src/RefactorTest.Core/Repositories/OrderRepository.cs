using RefactorTest.Core.Data;
using RefactorTest.Core.Models;

namespace RefactorTest.Core.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int id);
    Task<List<Order>> GetAllAsync();
    Task<List<Order>> GetByDateAsync(DateTime date);
    Task UpdateAsync(Order order);
}

public class OrderRepository : IOrderRepository
{
    private readonly InMemoryStore _store;

    public OrderRepository(InMemoryStore store)
    {
        _store = store;
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        await SimulateDbCall();
        return _store.Orders.FirstOrDefault(o => o.Id == id);
    }

    public async Task<List<Order>> GetAllAsync()
    {
        await SimulateDbCall();
        return _store.Orders.ToList();
    }

    public async Task<List<Order>> GetByDateAsync(DateTime date)
    {
        await SimulateDbCall();
        return _store.Orders
            .Where(o => o.CreatedAt.Date == date.Date)
            .ToList();
    }

    public async Task UpdateAsync(Order order)
    {
        await SimulateDbCall();
        var existing = _store.Orders.FirstOrDefault(o => o.Id == order.Id);
        if (existing != null)
        {
            existing.Status = order.Status;
            existing.Amount = order.Amount;
        }
    }

    private static async Task SimulateDbCall()
    {
        await Task.Delay(1);
    }
}

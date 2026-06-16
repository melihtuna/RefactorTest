using RefactorTest.Core.Data;
using RefactorTest.Core.Models;

namespace RefactorTest.Core.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly InMemoryDataStore _store;

    public CustomerRepository(InMemoryDataStore store)
    {
        _store = store;
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        await SimulateDbLatency();
        return _store.Customers.FirstOrDefault(c => c.Id == id);
    }

    public async Task<List<Customer>> GetAllAsync()
    {
        await SimulateDbLatency();
        return _store.Customers.ToList();
    }

    public async Task<List<Customer>> GetActiveAsync()
    {
        await SimulateDbLatency();
        return _store.Customers.Where(c => c.IsActive).ToList();
    }

    public async Task<Customer> AddAsync(Customer customer)
    {
        await SimulateDbLatency();
        customer.Id = _store.NextCustomerId++;
        customer.CreatedAt = DateTime.UtcNow;
        _store.Customers.Add(customer);
        return customer;
    }

    public async Task UpdateAsync(Customer customer)
    {
        await SimulateDbLatency();
        var existing = _store.Customers.FirstOrDefault(c => c.Id == customer.Id);
        if (existing != null)
        {
            existing.Name = customer.Name;
            existing.Email = customer.Email;
            existing.CountryCode = customer.CountryCode;
            existing.IsActive = customer.IsActive;
            existing.LifetimeSpend = customer.LifetimeSpend;
        }
    }

    public async Task<decimal> GetLifetimeSpendAsync(int customerId)
    {
        await SimulateDbLatency();
        var customer = _store.Customers.FirstOrDefault(c => c.Id == customerId);
        return customer?.LifetimeSpend ?? 0m;
    }

    private static async Task SimulateDbLatency()
    {
        await Task.Delay(1);
    }
}

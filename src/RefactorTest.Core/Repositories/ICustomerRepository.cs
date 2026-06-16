using RefactorTest.Core.Models;

namespace RefactorTest.Core.Repositories;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(int id);
    Task<List<Customer>> GetAllAsync();
    Task<List<Customer>> GetActiveAsync();
    Task<Customer> AddAsync(Customer customer);
    Task UpdateAsync(Customer customer);
    Task<decimal> GetLifetimeSpendAsync(int customerId);
}

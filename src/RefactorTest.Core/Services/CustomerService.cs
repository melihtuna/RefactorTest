using RefactorTest.Core.Models;
using RefactorTest.Core.Repositories;

namespace RefactorTest.Core.Services;

public interface ICustomerService
{
    Task<Customer?> GetCustomerAsync(int id);
    Task<List<Customer>> GetAllCustomersAsync();
    Task<Customer> RegisterCustomerAsync(string name, string email, string countryCode);
    Task DeactivateCustomerAsync(int id);
    Task<CustomerProfileDto> GetCustomerProfileAsync(int id);
}

public class CustomerProfileDto
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal LifetimeSpend { get; set; }
    public decimal OrderTotal { get; set; }
    public int OrderCount { get; set; }
    public string ActivityLevel { get; set; } = string.Empty;
}

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IOrderRepository _orderRepository;

    public CustomerService(ICustomerRepository customerRepository, IOrderRepository orderRepository)
    {
        _customerRepository = customerRepository;
        _orderRepository = orderRepository;
    }

    public async Task<Customer?> GetCustomerAsync(int id)
    {
        return await _customerRepository.GetByIdAsync(id);
    }

    public async Task<List<Customer>> GetAllCustomersAsync()
    {
        return await _customerRepository.GetAllAsync();
    }

    public async Task<Customer> RegisterCustomerAsync(string name, string email, string countryCode)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required");
        }

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            throw new ArgumentException("Valid email is required");
        }

        var customer = new Customer
        {
            Name = name,
            Email = email,
            CountryCode = countryCode,
            IsActive = true,
            LifetimeSpend = 0m
        };

        return await _customerRepository.AddAsync(customer);
    }

    public async Task DeactivateCustomerAsync(int id)
    {
        var customer = await _customerRepository.GetByIdAsync(id);
        if (customer == null)
        {
            throw new InvalidOperationException($"Customer {id} not found");
        }

        customer.IsActive = false;
        await _customerRepository.UpdateAsync(customer);
    }

    public async Task<CustomerProfileDto> GetCustomerProfileAsync(int id)
    {
        var customer = await _customerRepository.GetByIdAsync(id);
        if (customer == null)
        {
            throw new InvalidOperationException($"Customer {id} not found");
        }

        var orders = await _orderRepository.GetByCustomerIdAsync(id);
        var orderTotal = await _orderRepository.GetTotalAmountByCustomerAsync(id);
        var lifetimeSpend = await _customerRepository.GetLifetimeSpendAsync(id);

        decimal calculatedTotal = 0m;
        foreach (var order in orders)
        {
            if (order.Status == Models.OrderStatus.Completed)
            {
                calculatedTotal += order.Amount;
            }
        }

        string activityLevel;
        if (orders.Count >= 10)
        {
            activityLevel = "high";
        }
        else if (orders.Count >= 3)
        {
            activityLevel = "medium";
        }
        else
        {
            activityLevel = "low";
        }

        return new CustomerProfileDto
        {
            CustomerId = customer.Id,
            Name = customer.Name,
            Email = customer.Email,
            LifetimeSpend = lifetimeSpend,
            OrderTotal = orderTotal,
            OrderCount = orders.Count,
            ActivityLevel = activityLevel
        };
    }
}

using RefactorTest.Core.Models;

namespace RefactorTest.Core.Data;

public class InMemoryDataStore
{
    public List<Customer> Customers { get; } = new();
    public List<Merchant> Merchants { get; } = new();
    public List<Order> Orders { get; } = new();
    public List<Payment> Payments { get; } = new();
    public List<Report> Reports { get; } = new();
    public int NextCustomerId { get; set; } = 1;
    public int NextMerchantId { get; set; } = 1;
    public int NextOrderId { get; set; } = 1;
    public int NextPaymentId { get; set; } = 1;
    public int NextReportId { get; set; } = 1;

    public static InMemoryDataStore CreateWithSeedData()
    {
        var store = new InMemoryDataStore();

        store.Customers.AddRange(new[]
        {
            new Customer { Id = 1, Name = "Alice Johnson", Email = "alice@example.com", CountryCode = "US", CreatedAt = DateTime.UtcNow.AddMonths(-6), IsActive = true, LifetimeSpend = 2450.00m },
            new Customer { Id = 2, Name = "Bob Smith", Email = "bob@example.com", CountryCode = "US", CreatedAt = DateTime.UtcNow.AddMonths(-3), IsActive = true, LifetimeSpend = 890.50m },
            new Customer { Id = 3, Name = "Carol Müller", Email = "carol@example.de", CountryCode = "DE", CreatedAt = DateTime.UtcNow.AddMonths(-12), IsActive = true, LifetimeSpend = 5200.00m },
            new Customer { Id = 4, Name = "David Lee", Email = "david@example.com", CountryCode = "US", CreatedAt = DateTime.UtcNow.AddMonths(-1), IsActive = false, LifetimeSpend = 120.00m },
            new Customer { Id = 5, Name = "Eva Novak", Email = "eva@example.cz", CountryCode = "CZ", CreatedAt = DateTime.UtcNow.AddDays(-15), IsActive = true, LifetimeSpend = 340.75m }
        });
        store.NextCustomerId = 6;

        store.Merchants.AddRange(new[]
        {
            new Merchant { Id = 1, Name = "TechGadgets Inc", Category = "Electronics", CommissionRate = 0.025m, IsActive = true, JoinedAt = DateTime.UtcNow.AddYears(-2) },
            new Merchant { Id = 2, Name = "FreshFoods Market", Category = "Grocery", CommissionRate = 0.015m, IsActive = true, JoinedAt = DateTime.UtcNow.AddYears(-1) },
            new Merchant { Id = 3, Name = "StyleHub Fashion", Category = "Apparel", CommissionRate = 0.030m, IsActive = true, JoinedAt = DateTime.UtcNow.AddMonths(-8) },
            new Merchant { Id = 4, Name = "BookWorld", Category = "Books", CommissionRate = 0.020m, IsActive = false, JoinedAt = DateTime.UtcNow.AddYears(-3) }
        });
        store.NextMerchantId = 5;

        var baseDate = DateTime.UtcNow.Date.AddDays(-30);
        store.Orders.AddRange(new[]
        {
            new Order { Id = 1, CustomerId = 1, MerchantId = 1, Amount = 299.99m, Status = OrderStatus.Completed, CreatedAt = baseDate.AddDays(1), CompletedAt = baseDate.AddDays(2), Description = "Wireless headphones" },
            new Order { Id = 2, CustomerId = 1, MerchantId = 2, Amount = 45.50m, Status = OrderStatus.Completed, CreatedAt = baseDate.AddDays(3), CompletedAt = baseDate.AddDays(3), Description = "Weekly groceries" },
            new Order { Id = 3, CustomerId = 2, MerchantId = 1, Amount = 1299.00m, Status = OrderStatus.Completed, CreatedAt = baseDate.AddDays(5), CompletedAt = baseDate.AddDays(7), Description = "Laptop stand bundle" },
            new Order { Id = 4, CustomerId = 3, MerchantId = 3, Amount = 89.99m, Status = OrderStatus.Shipped, CreatedAt = baseDate.AddDays(10), Description = "Summer dress" },
            new Order { Id = 5, CustomerId = 3, MerchantId = 1, Amount = 549.00m, Status = OrderStatus.Completed, CreatedAt = baseDate.AddDays(12), CompletedAt = baseDate.AddDays(14), Description = "Smart watch" },
            new Order { Id = 6, CustomerId = 5, MerchantId = 2, Amount = 32.00m, Status = OrderStatus.Pending, CreatedAt = baseDate.AddDays(20), Description = "Organic produce" },
            new Order { Id = 7, CustomerId = 2, MerchantId = 3, Amount = 175.00m, Status = OrderStatus.Cancelled, CreatedAt = baseDate.AddDays(22), Description = "Jacket - size issue" },
            new Order { Id = 8, CustomerId = 1, MerchantId = 3, Amount = 2100.00m, Status = OrderStatus.Completed, CreatedAt = baseDate.AddDays(25), CompletedAt = baseDate.AddDays(27), Description = "Designer coat" }
        });
        store.NextOrderId = 9;

        store.Payments.AddRange(new[]
        {
            new Payment { Id = 1, OrderId = 1, Amount = 299.99m, Status = PaymentStatus.Captured, PaymentMethod = "card", TransactionRef = "txn_001", ProcessedAt = baseDate.AddDays(2), FeeAmount = 9.00m },
            new Payment { Id = 2, OrderId = 2, Amount = 45.50m, Status = PaymentStatus.Captured, PaymentMethod = "card", TransactionRef = "txn_002", ProcessedAt = baseDate.AddDays(3), FeeAmount = 1.62m },
            new Payment { Id = 3, OrderId = 3, Amount = 1299.00m, Status = PaymentStatus.Captured, PaymentMethod = "card", TransactionRef = "txn_003", ProcessedAt = baseDate.AddDays(7), FeeAmount = 37.97m },
            new Payment { Id = 4, OrderId = 5, Amount = 549.00m, Status = PaymentStatus.Captured, PaymentMethod = "bank_transfer", TransactionRef = "txn_004", ProcessedAt = baseDate.AddDays(14), FeeAmount = 16.22m },
            new Payment { Id = 5, OrderId = 8, Amount = 2100.00m, Status = PaymentStatus.Captured, PaymentMethod = "card", TransactionRef = "txn_005", ProcessedAt = baseDate.AddDays(27), FeeAmount = 61.20m },
            new Payment { Id = 6, OrderId = 7, Amount = 175.00m, Status = PaymentStatus.Refunded, PaymentMethod = "card", TransactionRef = "txn_006", ProcessedAt = baseDate.AddDays(23), FeeAmount = 5.38m }
        });
        store.NextPaymentId = 7;

        return store;
    }
}

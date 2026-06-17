using RefactorTest.Core.Models;

namespace RefactorTest.Core.Data;

public class InMemoryStore
{
    public List<Order> Orders { get; } = new();
    public List<Payment> Payments { get; } = new();
    public int NextOrderId { get; set; } = 1;
    public int NextPaymentId { get; set; } = 1;

    public static InMemoryStore CreateWithSeedData()
    {
        var store = new InMemoryStore();
        var today = DateTime.UtcNow.Date;

        store.Orders.AddRange(new[]
        {
            new Order { Id = 1, Amount = 100m, Status = OrderStatus.Completed, CreatedAt = today.AddDays(-2), Description = "Widget" },
            new Order { Id = 2, Amount = 250m, Status = OrderStatus.Completed, CreatedAt = today.AddDays(-1), Description = "Gadget" },
            new Order { Id = 3, Amount = 75m, Status = OrderStatus.Pending, CreatedAt = today, Description = "Cable" },
            new Order { Id = 4, Amount = 400m, Status = OrderStatus.Completed, CreatedAt = today, Description = "Monitor" },
            new Order { Id = 5, Amount = 50m, Status = OrderStatus.Cancelled, CreatedAt = today, Description = "Returned item" }
        });
        store.NextOrderId = 6;

        store.Payments.AddRange(new[]
        {
            new Payment { Id = 1, OrderId = 1, Amount = 100m, FeeAmount = 3.20m, Status = PaymentStatus.Captured, ProcessedAt = today.AddDays(-2) },
            new Payment { Id = 2, OrderId = 2, Amount = 250m, FeeAmount = 7.55m, Status = PaymentStatus.Captured, ProcessedAt = today.AddDays(-1) },
            new Payment { Id = 3, OrderId = 4, Amount = 400m, FeeAmount = 11.90m, Status = PaymentStatus.Captured, ProcessedAt = today }
        });
        store.NextPaymentId = 4;

        return store;
    }
}

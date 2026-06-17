using RefactorTest.Core.Data;
using RefactorTest.Core.Models;

namespace RefactorTest.Core.Repositories;

public interface IPaymentRepository
{
    Task<Payment?> GetByOrderIdAsync(int orderId);
    Task<Payment> AddAsync(Payment payment);
}

public class PaymentRepository : IPaymentRepository
{
    private readonly InMemoryStore _store;

    public PaymentRepository(InMemoryStore store)
    {
        _store = store;
    }

    public async Task<Payment?> GetByOrderIdAsync(int orderId)
    {
        await SimulateDbCall();
        return _store.Payments.FirstOrDefault(p => p.OrderId == orderId);
    }

    public async Task<Payment> AddAsync(Payment payment)
    {
        await SimulateDbCall();
        payment.Id = _store.NextPaymentId++;
        payment.ProcessedAt = DateTime.UtcNow;
        _store.Payments.Add(payment);
        return payment;
    }

    private static async Task SimulateDbCall()
    {
        await Task.Delay(1);
    }
}

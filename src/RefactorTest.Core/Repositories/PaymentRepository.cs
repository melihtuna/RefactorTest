using RefactorTest.Core.Data;
using RefactorTest.Core.Models;

namespace RefactorTest.Core.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly InMemoryDataStore _store;

    public PaymentRepository(InMemoryDataStore store)
    {
        _store = store;
    }

    public async Task<Payment?> GetByIdAsync(int id)
    {
        await SimulateDbLatency();
        return _store.Payments.FirstOrDefault(p => p.Id == id);
    }

    public async Task<Payment?> GetByOrderIdAsync(int orderId)
    {
        await SimulateDbLatency();
        return _store.Payments.FirstOrDefault(p => p.OrderId == orderId);
    }

    public async Task<List<Payment>> GetAllAsync()
    {
        await SimulateDbLatency();
        return _store.Payments.ToList();
    }

    public async Task<List<Payment>> GetByDateRangeAsync(DateTime start, DateTime end)
    {
        await SimulateDbLatency();
        return _store.Payments
            .Where(p => p.ProcessedAt >= start && p.ProcessedAt <= end)
            .ToList();
    }

    public async Task<List<Payment>> GetByStatusAsync(PaymentStatus status)
    {
        await SimulateDbLatency();
        return _store.Payments.Where(p => p.Status == status).ToList();
    }

    public async Task<Payment> AddAsync(Payment payment)
    {
        await SimulateDbLatency();
        payment.Id = _store.NextPaymentId++;
        payment.ProcessedAt = DateTime.UtcNow;
        _store.Payments.Add(payment);
        return payment;
    }

    public async Task UpdateAsync(Payment payment)
    {
        await SimulateDbLatency();
        var existing = _store.Payments.FirstOrDefault(p => p.Id == payment.Id);
        if (existing != null)
        {
            existing.Status = payment.Status;
            existing.Amount = payment.Amount;
            existing.FeeAmount = payment.FeeAmount;
            existing.TransactionRef = payment.TransactionRef;
        }
    }

    public async Task<decimal> GetTotalFeesAsync(DateTime start, DateTime end)
    {
        await SimulateDbLatency();
        return _store.Payments
            .Where(p => p.ProcessedAt >= start && p.ProcessedAt <= end)
            .Sum(p => p.FeeAmount);
    }

    private static async Task SimulateDbLatency()
    {
        await Task.Delay(1);
    }
}

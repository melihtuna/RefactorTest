using RefactorTest.Core.Models;

namespace RefactorTest.Core.Repositories;

public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(int id);
    Task<Payment?> GetByOrderIdAsync(int orderId);
    Task<List<Payment>> GetAllAsync();
    Task<List<Payment>> GetByDateRangeAsync(DateTime start, DateTime end);
    Task<List<Payment>> GetByStatusAsync(PaymentStatus status);
    Task<Payment> AddAsync(Payment payment);
    Task UpdateAsync(Payment payment);
    Task<decimal> GetTotalFeesAsync(DateTime start, DateTime end);
}

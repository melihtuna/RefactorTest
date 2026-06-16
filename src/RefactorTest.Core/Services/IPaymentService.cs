using RefactorTest.Core.Models;

namespace RefactorTest.Core.Services;

public interface IPaymentService
{
    Task<Payment?> GetPaymentAsync(int id);
    Task<Payment?> GetPaymentByOrderAsync(int orderId);
    Task<List<Payment>> GetPaymentsInPeriodAsync(DateTime start, DateTime end);
    Task<Payment> ProcessPaymentForOrderAsync(int orderId, string paymentMethod);
    Task<Payment> RefundPaymentAsync(int paymentId);
    Task<decimal> CalculateTotalRevenueAsync(DateTime start, DateTime end);
}

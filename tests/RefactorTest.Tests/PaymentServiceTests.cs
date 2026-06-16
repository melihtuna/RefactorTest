using RefactorTest.Core.Models;
using RefactorTest.Core.Services;

namespace RefactorTest.Tests;

public class PaymentServiceTests
{
    private readonly TestServiceProvider _fixture = new();

    [Fact]
    public async Task GetPayment_ReturnsExistingPayment()
    {
        var service = _fixture.GetService<IPaymentService>();
        var payment = await service.GetPaymentAsync(1);
        Assert.NotNull(payment);
        Assert.Equal(PaymentStatus.Captured, payment.Status);
    }

    [Fact]
    public async Task ProcessPayment_CapturesPaymentForPendingOrder()
    {
        var service = _fixture.GetService<IPaymentService>();
        var payment = await service.ProcessPaymentForOrderAsync(6, "card");
        Assert.Equal(PaymentStatus.Captured, payment.Status);
        Assert.Equal(32.00m, payment.Amount);
        Assert.True(payment.FeeAmount > 0);
    }

    [Fact]
    public async Task ProcessPayment_AppliesVipDiscount()
    {
        var orderService = _fixture.GetService<IOrderService>();
        var paymentService = _fixture.GetService<IPaymentService>();
        var order = await orderService.CreateOrderAsync(3, 1, 200m, "VIP purchase");
        var payment = await paymentService.ProcessPaymentForOrderAsync(order.Id, "card");
        Assert.Equal(190.00m, payment.Amount);
    }

    [Fact]
    public async Task ProcessPayment_ThrowsForCancelledOrder()
    {
        var service = _fixture.GetService<IPaymentService>();
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.ProcessPaymentForOrderAsync(7, "card"));
    }

    [Fact]
    public async Task RefundPayment_RefundsCapturedPayment()
    {
        var service = _fixture.GetService<IPaymentService>();
        var payment = await service.RefundPaymentAsync(1);
        Assert.Equal(PaymentStatus.Refunded, payment.Status);
    }

    [Fact]
    public async Task RefundPayment_ThrowsForNonCaptured()
    {
        var service = _fixture.GetService<IPaymentService>();
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.RefundPaymentAsync(6));
    }

    [Fact]
    public async Task CalculateTotalRevenue_SumsCapturedPayments()
    {
        var service = _fixture.GetService<IPaymentService>();
        var start = DateTime.UtcNow.AddDays(-60);
        var end = DateTime.UtcNow;
        var revenue = await service.CalculateTotalRevenueAsync(start, end);
        Assert.True(revenue > 0);
    }
}

using RefactorTest.Core.Models;
using RefactorTest.Core.Services;

namespace RefactorTest.Tests;

public class PaymentServiceTests
{
    private readonly TestFixture _fixture = new();

    [Fact]
    public async Task ProcessPayment_CapturesPendingOrder()
    {
        var service = _fixture.Get<IPaymentService>();
        var payment = await service.ProcessPaymentAsync(3);
        Assert.Equal(PaymentStatus.Captured, payment.Status);
        Assert.Equal(75m, payment.Amount);
        Assert.Equal(2.48m, payment.FeeAmount);
    }

    [Fact]
    public async Task ProcessPayment_ReturnsExistingCapturedPayment()
    {
        var service = _fixture.Get<IPaymentService>();
        var first = await service.ProcessPaymentAsync(3);
        var second = await service.ProcessPaymentAsync(3);
        Assert.Equal(first.Id, second.Id);
    }

    [Fact]
    public async Task ProcessPayment_ThrowsForCancelledOrder()
    {
        var service = _fixture.Get<IPaymentService>();
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.ProcessPaymentAsync(5));
    }

    [Fact]
    public async Task GetByOrderId_ReturnsCapturedPayment()
    {
        var service = _fixture.Get<IPaymentService>();
        var payment = await service.GetByOrderIdAsync(1);
        Assert.NotNull(payment);
        Assert.Equal(100m, payment.Amount);
    }
}

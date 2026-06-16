using RefactorTest.Core.Models;
using RefactorTest.Core.Services;

namespace RefactorTest.Tests;

public class OrderServiceTests
{
    private readonly TestServiceProvider _fixture = new();

    [Fact]
    public async Task GetOrder_ReturnsExistingOrder()
    {
        var service = _fixture.GetService<IOrderService>();
        var order = await service.GetOrderAsync(1);
        Assert.NotNull(order);
        Assert.Equal(OrderStatus.Completed, order.Status);
    }

    [Fact]
    public async Task CreateOrder_CreatesPendingOrder()
    {
        var service = _fixture.GetService<IOrderService>();
        var order = await service.CreateOrderAsync(2, 1, 99.99m, "Test product");
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(99.99m, order.Amount);
    }

    [Fact]
    public async Task CreateOrder_ThrowsForInactiveCustomer()
    {
        var service = _fixture.GetService<IOrderService>();
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateOrderAsync(4, 1, 50m, "Test"));
    }

    [Fact]
    public async Task CreateOrder_ThrowsForInactiveMerchant()
    {
        var service = _fixture.GetService<IOrderService>();
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateOrderAsync(1, 4, 50m, "Test"));
    }

    [Fact]
    public async Task UpdateOrderStatus_UpdatesCorrectly()
    {
        var service = _fixture.GetService<IOrderService>();
        var order = await service.UpdateOrderStatusAsync(6, OrderStatus.Confirmed);
        Assert.Equal(OrderStatus.Confirmed, order.Status);
    }

    [Fact]
    public async Task GetOrderSummary_ReturnsCompleteData()
    {
        var service = _fixture.GetService<IOrderService>();
        var summary = await service.GetOrderSummaryAsync(1);
        Assert.Equal(1, summary.OrderId);
        Assert.Equal("Alice Johnson", summary.CustomerName);
        Assert.Equal("TechGadgets Inc", summary.MerchantName);
        Assert.True(summary.ProcessingFee > 0);
        Assert.True(summary.Commission > 0);
    }

    [Fact]
    public async Task GetCustomerOrderTotal_SumsCompletedOrders()
    {
        var service = _fixture.GetService<IOrderService>();
        var total = await service.GetCustomerOrderTotalAsync(1);
        Assert.True(total > 0);
    }
}

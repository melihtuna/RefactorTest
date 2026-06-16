using RefactorTest.Core.Models;
using RefactorTest.Core.Services;

namespace RefactorTest.Tests;

public class MerchantServiceTests
{
    private readonly TestServiceProvider _fixture = new();

    [Fact]
    public async Task GetMerchant_ReturnsExistingMerchant()
    {
        var service = _fixture.GetService<IMerchantService>();
        var merchant = await service.GetMerchantAsync(1);
        Assert.NotNull(merchant);
        Assert.Equal("TechGadgets Inc", merchant.Name);
    }

    [Fact]
    public async Task RegisterMerchant_CreatesNewMerchant()
    {
        var service = _fixture.GetService<IMerchantService>();
        var merchant = await service.RegisterMerchantAsync("New Shop", "Retail", 0.02m);
        Assert.True(merchant.Id > 0);
        Assert.Equal("New Shop", merchant.Name);
    }

    [Fact]
    public async Task RegisterMerchant_ThrowsForInvalidCommission()
    {
        var service = _fixture.GetService<IMerchantService>();
        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.RegisterMerchantAsync("Shop", "Retail", 0.75m));
    }

    [Fact]
    public async Task GetMerchantStats_CalculatesRevenue()
    {
        var service = _fixture.GetService<IMerchantService>();
        var start = DateTime.UtcNow.AddDays(-60);
        var end = DateTime.UtcNow;
        var stats = await service.GetMerchantStatsAsync(1, start, end);
        Assert.Equal(1, stats.MerchantId);
        Assert.True(stats.CompletedOrders >= 1);
        Assert.True(stats.GrossRevenue > 0);
        Assert.True(stats.TotalCommission > 0);
    }
}

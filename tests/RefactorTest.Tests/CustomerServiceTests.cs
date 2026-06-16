using RefactorTest.Core.Models;
using RefactorTest.Core.Services;

namespace RefactorTest.Tests;

public class CustomerServiceTests
{
    private readonly TestServiceProvider _fixture = new();

    [Fact]
    public async Task GetCustomer_ReturnsExistingCustomer()
    {
        var service = _fixture.GetService<ICustomerService>();
        var customer = await service.GetCustomerAsync(1);
        Assert.NotNull(customer);
        Assert.Equal("Alice Johnson", customer.Name);
    }

    [Fact]
    public async Task RegisterCustomer_CreatesNewCustomer()
    {
        var service = _fixture.GetService<ICustomerService>();
        var customer = await service.RegisterCustomerAsync("Test User", "test@example.com", "US");
        Assert.True(customer.Id > 0);
        Assert.Equal("Test User", customer.Name);
        Assert.True(customer.IsActive);
    }

    [Fact]
    public async Task RegisterCustomer_ThrowsForInvalidEmail()
    {
        var service = _fixture.GetService<ICustomerService>();
        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.RegisterCustomerAsync("Test", "invalid-email", "US"));
    }

    [Fact]
    public async Task DeactivateCustomer_SetsInactive()
    {
        var service = _fixture.GetService<ICustomerService>();
        await service.DeactivateCustomerAsync(2);
        var customer = await service.GetCustomerAsync(2);
        Assert.NotNull(customer);
        Assert.False(customer.IsActive);
    }

    [Fact]
    public async Task GetCustomerProfile_ReturnsCorrectData()
    {
        var service = _fixture.GetService<ICustomerService>();
        var profile = await service.GetCustomerProfileAsync(1);
        Assert.Equal(1, profile.CustomerId);
        Assert.Equal("Alice Johnson", profile.Name);
        Assert.True(profile.OrderCount >= 1);
        Assert.Equal("medium", profile.ActivityLevel);
    }
}

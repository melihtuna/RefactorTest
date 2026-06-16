using Microsoft.Extensions.DependencyInjection;
using RefactorTest.Core.Data;
using RefactorTest.Core.Repositories;
using RefactorTest.Core.Services;

namespace RefactorTest.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddRefactorTestCore(this IServiceCollection services)
    {
        var store = InMemoryDataStore.CreateWithSeedData();
        services.AddSingleton(store);

        services.AddSingleton<ICustomerRepository, CustomerRepository>();
        services.AddSingleton<IMerchantRepository, MerchantRepository>();
        services.AddSingleton<IOrderRepository, OrderRepository>();
        services.AddSingleton<IPaymentRepository, PaymentRepository>();

        services.AddScoped<PaymentProcessor>();
        services.AddScoped<ReportGenerator>();
        services.AddScoped<FeeCalculator>();

        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IMerchantService, MerchantService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IReportService, ReportService>();

        return services;
    }
}

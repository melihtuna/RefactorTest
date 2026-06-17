using Microsoft.Extensions.DependencyInjection;
using RefactorTest.Core.Data;
using RefactorTest.Core.Repositories;
using RefactorTest.Core.Services;

namespace RefactorTest.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddRefactorTestCore(this IServiceCollection services)
    {
        services.AddSingleton(InMemoryStore.CreateWithSeedData());
        services.AddSingleton<IOrderRepository, OrderRepository>();
        services.AddSingleton<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IReportService, ReportService>();
        return services;
    }
}

using RefactorTest.Core.Common;
using RefactorTest.Core.Data;
using RefactorTest.Core.Models;
using RefactorTest.Core.Repositories;

namespace RefactorTest.Core.Services;

public class ReportGenerator
{
    private readonly IOrderRepository _orderRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IMerchantRepository _merchantRepository;
    private readonly InMemoryDataStore _dataStore;

    public ReportGenerator(
        IOrderRepository orderRepository,
        IPaymentRepository paymentRepository,
        ICustomerRepository customerRepository,
        IMerchantRepository merchantRepository,
        InMemoryDataStore dataStore)
    {
        _orderRepository = orderRepository;
        _paymentRepository = paymentRepository;
        _customerRepository = customerRepository;
        _merchantRepository = merchantRepository;
        _dataStore = dataStore;
    }

    public async Task<Report> BuildDailySalesReport(DateTime date)
    {
        var start = date.Date;
        var end = date.Date.AddDays(1).AddTicks(-1);

        var orders = await _orderRepository.GetByDateRangeAsync(start, end);
        var completedOrders = orders.Where(o => o.Status == OrderStatus.Completed).ToList();

        var report = new Report
        {
            Id = _dataStore.NextReportId++,
            Type = ReportType.DailySales,
            GeneratedAt = DateTime.UtcNow,
            PeriodStart = start,
            PeriodEnd = end,
            Title = $"Daily Sales - {date:yyyy-MM-dd}",
            LineItems = new List<ReportLineItem>()
        };

        foreach (var order in completedOrders)
        {
            var merchant = await _merchantRepository.GetByIdAsync(order.MerchantId);
            var customer = await _customerRepository.GetByIdAsync(order.CustomerId);

            report.LineItems.Add(new ReportLineItem
            {
                Label = $"Order #{order.Id}",
                Category = merchant?.Category ?? "Unknown",
                Amount = order.Amount,
                Count = 1,
                Metadata = $"{customer?.Name}|{merchant?.Name}"
            });
        }

        report.TotalAmount = completedOrders.Sum(o => o.Amount);
        report.RecordCount = completedOrders.Count;
        _dataStore.Reports.Add(report);
        return report;
    }

    public async Task<Report> BuildMerchantSummaryReport(int merchantId, DateTime start, DateTime end)
    {
        var merchant = await _merchantRepository.GetByIdAsync(merchantId);
        if (merchant == null)
        {
            throw new InvalidOperationException($"Merchant {merchantId} not found");
        }

        var orders = await _orderRepository.GetByMerchantIdAsync(merchantId);
        var periodOrders = orders
            .Where(o => o.CreatedAt >= start && o.CreatedAt <= end)
            .ToList();

        var report = new Report
        {
            Id = _dataStore.NextReportId++,
            Type = ReportType.MerchantSummary,
            GeneratedAt = DateTime.UtcNow,
            PeriodStart = start,
            PeriodEnd = end,
            Title = $"Merchant Summary - {merchant.Name}",
            LineItems = new List<ReportLineItem>()
        };

        decimal totalRevenue = 0m;
        decimal totalCommission = 0m;

        foreach (var order in periodOrders)
        {
            if (order.Status == OrderStatus.Completed)
            {
                var commission = Math.Round(order.Amount * merchant.CommissionRate, 2);
                totalRevenue += order.Amount;
                totalCommission += commission;

                report.LineItems.Add(new ReportLineItem
                {
                    Label = order.Description,
                    Category = order.Status.ToString(),
                    Amount = order.Amount,
                    Count = 1,
                    Metadata = $"commission={commission}"
                });
            }
        }

        report.LineItems.Add(new ReportLineItem
        {
            Label = "Total Commission",
            Category = "Summary",
            Amount = totalCommission,
            Count = periodOrders.Count,
            Metadata = $"rate={merchant.CommissionRate}"
        });

        report.TotalAmount = totalRevenue;
        report.RecordCount = periodOrders.Count;
        _dataStore.Reports.Add(report);
        return report;
    }

    public async Task<Report> BuildCustomerActivityReport(int customerId, DateTime start, DateTime end)
    {
        var customer = await _customerRepository.GetByIdAsync(customerId);
        if (customer == null)
        {
            throw new InvalidOperationException($"Customer {customerId} not found");
        }

        var orders = await _orderRepository.GetByCustomerIdAsync(customerId);
        var periodOrders = orders
            .Where(o => o.CreatedAt >= start && o.CreatedAt <= end)
            .ToList();

        var report = new Report
        {
            Id = _dataStore.NextReportId++,
            Type = ReportType.CustomerActivity,
            GeneratedAt = DateTime.UtcNow,
            PeriodStart = start,
            PeriodEnd = end,
            Title = $"Customer Activity - {customer.Name}",
            LineItems = new List<ReportLineItem>()
        };

        foreach (var order in periodOrders)
        {
            var merchant = await _merchantRepository.GetByIdAsync(order.MerchantId);
            var payment = await _paymentRepository.GetByOrderIdAsync(order.Id);

            report.LineItems.Add(new ReportLineItem
            {
                Label = order.Description,
                Category = order.Status.ToString(),
                Amount = order.Amount,
                Count = 1,
                Metadata = $"{merchant?.Name}|{payment?.Status}"
            });
        }

        report.TotalAmount = periodOrders
            .Where(o => o.Status == OrderStatus.Completed)
            .Sum(o => o.Amount);
        report.RecordCount = periodOrders.Count;
        _dataStore.Reports.Add(report);
        return report;
    }

    public async Task<Report> BuildPaymentReconciliationReport(DateTime start, DateTime end)
    {
        var payments = await _paymentRepository.GetByDateRangeAsync(start, end);

        var report = new Report
        {
            Id = _dataStore.NextReportId++,
            Type = ReportType.PaymentReconciliation,
            GeneratedAt = DateTime.UtcNow,
            PeriodStart = start,
            PeriodEnd = end,
            Title = "Payment Reconciliation",
            LineItems = new List<ReportLineItem>()
        };

        var statusGroups = payments.GroupBy(p => p.Status);
        foreach (var group in statusGroups)
        {
            report.LineItems.Add(new ReportLineItem
            {
                Label = group.Key.ToString(),
                Category = "PaymentStatus",
                Amount = group.Sum(p => p.Amount),
                Count = group.Count(),
                Metadata = $"fees={group.Sum(p => p.FeeAmount)}"
            });
        }

        report.TotalAmount = payments
            .Where(p => p.Status == PaymentStatus.Captured)
            .Sum(p => p.Amount);
        report.RecordCount = payments.Count;
        _dataStore.Reports.Add(report);
        return report;
    }
}

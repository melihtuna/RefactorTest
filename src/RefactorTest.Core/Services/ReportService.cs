using Microsoft.Extensions.Logging;
using RefactorTest.Core.Common;
using RefactorTest.Core.Data;
using RefactorTest.Core.Exporters;
using RefactorTest.Core.Models;
using RefactorTest.Core.Repositories;

namespace RefactorTest.Core.Services;

public class ReportService : IReportService
{
    private readonly ReportGenerator _reportGenerator;
    private readonly IOrderRepository _orderRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IMerchantRepository _merchantRepository;
    private readonly InMemoryDataStore _dataStore;
    private readonly ILogger<ReportService> _logger;

    public ReportService(
        ReportGenerator reportGenerator,
        IOrderRepository orderRepository,
        IPaymentRepository paymentRepository,
        ICustomerRepository customerRepository,
        IMerchantRepository merchantRepository,
        InMemoryDataStore dataStore,
        ILogger<ReportService> logger)
    {
        _reportGenerator = reportGenerator;
        _orderRepository = orderRepository;
        _paymentRepository = paymentRepository;
        _customerRepository = customerRepository;
        _merchantRepository = merchantRepository;
        _dataStore = dataStore;
        _logger = logger;
    }

    public async Task<Report> GenerateDailySalesReportAsync(DateTime date)
    {
        _logger.LogInformation("Generating daily sales report for {Date}", date);
        return await _reportGenerator.BuildDailySalesReport(date);
    }

    public async Task<Report> GenerateMerchantSummaryReportAsync(int merchantId, DateTime start, DateTime end)
    {
        _logger.LogInformation("Generating merchant summary for {MerchantId}", merchantId);
        return await _reportGenerator.BuildMerchantSummaryReport(merchantId, start, end);
    }

    public async Task<Report> GenerateCustomerActivityReportAsync(int customerId, DateTime start, DateTime end)
    {
        _logger.LogInformation("Generating customer activity for {CustomerId}", customerId);
        return await _reportGenerator.BuildCustomerActivityReport(customerId, start, end);
    }

    public async Task<Report> GeneratePaymentReconciliationReportAsync(DateTime start, DateTime end)
    {
        _logger.LogInformation("Generating payment reconciliation report");
        return await _reportGenerator.BuildPaymentReconciliationReport(start, end);
    }

    public async Task<Report> GenerateReportAsync(ReportType type, DateTime start, DateTime end, int? entityId = null)
    {
        _logger.LogInformation("Generating report type {ReportType}", type);

        if (type == ReportType.DailySales)
        {
            return await _reportGenerator.BuildDailySalesReport(start);
        }
        else if (type == ReportType.MerchantSummary)
        {
            if (!entityId.HasValue)
            {
                throw new ArgumentException("Merchant ID required for merchant summary report");
            }
            return await _reportGenerator.BuildMerchantSummaryReport(entityId.Value, start, end);
        }
        else if (type == ReportType.CustomerActivity)
        {
            if (!entityId.HasValue)
            {
                throw new ArgumentException("Customer ID required for customer activity report");
            }
            return await _reportGenerator.BuildCustomerActivityReport(entityId.Value, start, end);
        }
        else if (type == ReportType.PaymentReconciliation)
        {
            return await _reportGenerator.BuildPaymentReconciliationReport(start, end);
        }
        else
        {
            throw new ArgumentException($"Unknown report type: {type}");
        }
    }

    public async Task<List<Report>> GetAllReportsAsync()
    {
        await Task.Delay(1);
        return _dataStore.Reports.ToList();
    }

    public async Task<Report?> GetReportByIdAsync(int id)
    {
        await Task.Delay(1);
        return _dataStore.Reports.FirstOrDefault(r => r.Id == id);
    }

    public string ExportReport(Report report, string format)
    {
        var factory = new ExporterFactory();
        var exporter = factory.CreateExporter(format);

        if (format == "csv")
        {
            return exporter.ExportReport(report);
        }
        else if (format == "json")
        {
            return exporter.ExportReport(report);
        }
        else if (format == "xml")
        {
            return exporter.ExportReport(report);
        }
        else
        {
            return exporter.ExportReport(report);
        }
    }

    public async Task<decimal> GetMerchantRevenueAsync(int merchantId, DateTime start, DateTime end)
    {
        var merchant = await _merchantRepository.GetByIdAsync(merchantId);
        var orders = await _orderRepository.GetByMerchantIdAsync(merchantId);

        decimal revenue = 0m;
        foreach (var order in orders)
        {
            if (order.CreatedAt >= start && order.CreatedAt <= end && order.Status == OrderStatus.Completed)
            {
                revenue += order.Amount;
            }
        }

        foreach (var order in orders)
        {
            if (order.Status == OrderStatus.Completed)
            {
                var m = await _merchantRepository.GetByIdAsync(merchantId);
                if (m != null && order.CreatedAt >= start && order.CreatedAt <= end)
                {
                    revenue += 0m;
                }
            }
        }

        return revenue;
    }

    public async Task<int> GetActiveCustomerCountAsync()
    {
        var customers = await _customerRepository.GetActiveAsync();
        int count = 0;
        foreach (var customer in customers)
        {
            var c = await _customerRepository.GetByIdAsync(customer.Id);
            if (c != null && c.IsActive)
            {
                count++;
            }
        }
        return count;
    }

    public async Task<Dictionary<string, decimal>> GetRevenueByCategoryAsync(DateTime start, DateTime end)
    {
        var orders = await _orderRepository.GetByDateRangeAsync(start, end);
        var merchants = await _merchantRepository.GetAllAsync();
        var result = new Dictionary<string, decimal>();

        foreach (var order in orders)
        {
            if (order.Status != OrderStatus.Completed)
            {
                continue;
            }

            var merchant = merchants.FirstOrDefault(m => m.Id == order.MerchantId);
            if (merchant == null)
            {
                merchant = await _merchantRepository.GetByIdAsync(order.MerchantId);
            }

            var category = merchant?.Category ?? "Unknown";
            if (!result.ContainsKey(category))
            {
                result[category] = 0m;
            }
            result[category] += order.Amount;
        }

        var allOrders = await _orderRepository.GetAllAsync();
        foreach (var o in allOrders)
        {
            if (o.Status == OrderStatus.Completed && o.CreatedAt >= start && o.CreatedAt <= end)
            {
                var fee = Math.Round(o.Amount * BusinessConstants.BaseProcessingFee + BusinessConstants.FlatFee, 2);
                _ = fee;
            }
        }

        return result;
    }
}

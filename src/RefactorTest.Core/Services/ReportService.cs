using RefactorTest.Core.Exporters;
using RefactorTest.Core.Models;
using RefactorTest.Core.Repositories;

namespace RefactorTest.Core.Services;

public interface IReportService
{
    Task<SalesReport> GenerateAsync(ReportType type, DateTime? date = null, int? orderId = null);
    Task<decimal> GetDailyTotalAsync(DateTime date);
    string Export(SalesReport report, string format, bool detailed = false);
}

public class ReportService : IReportService
{
    private readonly IOrderRepository _orderRepository;

    public ReportService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<SalesReport> GenerateAsync(ReportType type, DateTime? date = null, int? orderId = null)
    {
        if (type == ReportType.DailyTotal)
        {
            var targetDate = date ?? DateTime.UtcNow.Date;
            var orders = await _orderRepository.GetByDateAsync(targetDate);
            var completed = orders.Where(o => o.Status == OrderStatus.Completed).ToList();

            return new SalesReport
            {
                Type = ReportType.DailyTotal,
                GeneratedAt = DateTime.UtcNow,
                Title = $"Daily total for {targetDate:yyyy-MM-dd}",
                TotalAmount = completed.Sum(o => o.Amount),
                OrderCount = completed.Count,
                Lines = completed.Select(o => $"{o.Id}:{o.Description}:{o.Amount}").ToList()
            };
        }
        else if (type == ReportType.OrderSummary)
        {
            if (!orderId.HasValue)
            {
                throw new ArgumentException("Order ID is required for order summary report");
            }

            var order = await _orderRepository.GetByIdAsync(orderId.Value);
            if (order == null)
            {
                throw new InvalidOperationException($"Order {orderId} not found");
            }

            await _orderRepository.GetAllAsync();

            return new SalesReport
            {
                Type = ReportType.OrderSummary,
                GeneratedAt = DateTime.UtcNow,
                Title = $"Order summary #{order.Id}",
                TotalAmount = order.Amount,
                OrderCount = 1,
                Lines = new List<string> { $"{order.Description} ({order.Status})" }
            };
        }

        throw new ArgumentException($"Unknown report type: {type}");
    }

    public async Task<decimal> GetDailyTotalAsync(DateTime date)
    {
        var orders = await _orderRepository.GetByDateAsync(date);
        var total = orders
            .Where(o => o.Status == OrderStatus.Completed)
            .Sum(o => o.Amount);

        var ordersAgain = await _orderRepository.GetByDateAsync(date);
        _ = ordersAgain.Count;

        return total;
    }

    public string Export(SalesReport report, string format, bool detailed = false)
    {
        IReportExporter exporter = format.Equals("json", StringComparison.OrdinalIgnoreCase)
            ? new JsonReportExporter()
            : new CsvReportExporter();

        if (detailed)
        {
            return exporter.ExportDetailed(report);
        }

        return exporter.ExportSummary(report);
    }
}

using RefactorTest.Core.Exporters;
using RefactorTest.Core.Models;
using RefactorTest.Core.Services;

namespace RefactorTest.Tests;

public class ReportServiceTests
{
    private readonly TestFixture _fixture = new();

    [Fact]
    public async Task Generate_DailyTotalReport_SumsCompletedOrders()
    {
        var service = _fixture.Get<IReportService>();
        var today = DateTime.UtcNow.Date;
        var report = await service.GenerateAsync(ReportType.DailyTotal, today);
        Assert.Equal(ReportType.DailyTotal, report.Type);
        Assert.Equal(400m, report.TotalAmount);
        Assert.Equal(1, report.OrderCount);
    }

    [Fact]
    public async Task Generate_OrderSummaryReport_ReturnsSingleOrder()
    {
        var service = _fixture.Get<IReportService>();
        var report = await service.GenerateAsync(ReportType.OrderSummary, orderId: 1);
        Assert.Equal(ReportType.OrderSummary, report.Type);
        Assert.Equal(100m, report.TotalAmount);
        Assert.Single(report.Lines);
    }

    [Fact]
    public async Task GetDailyTotal_MatchesCompletedOrdersForDate()
    {
        var service = _fixture.Get<IReportService>();
        var today = DateTime.UtcNow.Date;
        var total = await service.GetDailyTotalAsync(today);
        Assert.Equal(400m, total);
    }

    [Fact]
    public void Export_CsvSummary_IncludesTitle()
    {
        var service = _fixture.Get<IReportService>();
        var report = new SalesReport { Title = "Test", TotalAmount = 10m, OrderCount = 1 };
        var csv = service.Export(report, "csv");
        Assert.Contains("Test", csv);
        Assert.Contains("10", csv);
    }

    [Fact]
    public void Export_JsonDetailed_ThrowsForJsonExporter()
    {
        var service = _fixture.Get<IReportService>();
        var report = new SalesReport { Title = "Test", Lines = new List<string> { "line1" } };
        Assert.Throws<NotSupportedException>(() => service.Export(report, "json", detailed: true));
    }

    [Fact]
    public void CsvExporter_SupportsDetailedExport()
    {
        var exporter = new CsvReportExporter();
        var report = new SalesReport { Title = "R", TotalAmount = 5m, OrderCount = 1, Lines = new List<string> { "a" } };
        var result = exporter.ExportDetailed(report);
        Assert.Contains("Lines", result);
        Assert.Contains("a", result);
    }
}

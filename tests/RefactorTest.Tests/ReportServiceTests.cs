using RefactorTest.Core.Models;
using RefactorTest.Core.Services;

namespace RefactorTest.Tests;

public class ReportServiceTests
{
    private readonly TestServiceProvider _fixture = new();

    [Fact]
    public async Task GenerateDailySalesReport_CreatesReport()
    {
        var service = _fixture.GetService<IReportService>();
        var date = DateTime.UtcNow.AddDays(-29).Date;
        var report = await service.GenerateDailySalesReportAsync(date);
        Assert.Equal(ReportType.DailySales, report.Type);
        Assert.True(report.RecordCount >= 0);
    }

    [Fact]
    public async Task GenerateMerchantSummaryReport_IncludesCommission()
    {
        var service = _fixture.GetService<IReportService>();
        var start = DateTime.UtcNow.AddDays(-60);
        var end = DateTime.UtcNow;
        var report = await service.GenerateMerchantSummaryReportAsync(1, start, end);
        Assert.Equal(ReportType.MerchantSummary, report.Type);
        Assert.Contains(report.LineItems, i => i.Label == "Total Commission");
    }

    [Fact]
    public async Task GenerateCustomerActivityReport_ListsOrders()
    {
        var service = _fixture.GetService<IReportService>();
        var start = DateTime.UtcNow.AddDays(-60);
        var end = DateTime.UtcNow;
        var report = await service.GenerateCustomerActivityReportAsync(1, start, end);
        Assert.Equal(ReportType.CustomerActivity, report.Type);
        Assert.True(report.RecordCount >= 1);
    }

    [Fact]
    public async Task GeneratePaymentReconciliationReport_GroupsByStatus()
    {
        var service = _fixture.GetService<IReportService>();
        var start = DateTime.UtcNow.AddDays(-60);
        var end = DateTime.UtcNow;
        var report = await service.GeneratePaymentReconciliationReportAsync(start, end);
        Assert.Equal(ReportType.PaymentReconciliation, report.Type);
        Assert.NotEmpty(report.LineItems);
    }

    [Fact]
    public async Task GenerateReport_RoutesByType()
    {
        var service = _fixture.GetService<IReportService>();
        var start = DateTime.UtcNow.AddDays(-60);
        var end = DateTime.UtcNow;
        var report = await service.GenerateReportAsync(ReportType.MerchantSummary, start, end, 1);
        Assert.Equal(ReportType.MerchantSummary, report.Type);
    }

    [Fact]
    public void ExportReport_CsvFormat()
    {
        var service = _fixture.GetService<IReportService>();
        var report = new Report
        {
            Id = 99,
            Type = ReportType.DailySales,
            Title = "Test",
            TotalAmount = 100m,
            RecordCount = 1,
            LineItems = new List<ReportLineItem>
            {
                new() { Label = "Item1", Amount = 100m, Count = 1 }
            }
        };
        var content = service.ExportReport(report, "csv");
        Assert.Contains("Test", content);
        Assert.Contains("Item1", content);
    }

    [Fact]
    public async Task GetRevenueByCategory_GroupsCorrectly()
    {
        var service = _fixture.GetService<IReportService>();
        var start = DateTime.UtcNow.AddDays(-60);
        var end = DateTime.UtcNow;
        var revenue = await service.GetRevenueByCategoryAsync(start, end);
        Assert.NotEmpty(revenue);
        Assert.True(revenue.Values.Sum() > 0);
    }

    [Fact]
    public async Task GetActiveCustomerCount_ReturnsCount()
    {
        var service = _fixture.GetService<IReportService>();
        var count = await service.GetActiveCustomerCountAsync();
        Assert.Equal(4, count);
    }
}

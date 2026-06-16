using RefactorTest.Core.Exporters;
using RefactorTest.Core.Models;
using RefactorTest.Core.Services;

namespace RefactorTest.Tests;

public class ExporterTests
{
    [Fact]
    public void CsvExporter_ExportsCustomers()
    {
        var exporter = new CsvDataExporter();
        var customers = new List<Customer>
        {
            new() { Id = 1, Name = "Test", Email = "t@e.com", CountryCode = "US" }
        };
        var result = exporter.ExportCustomers(customers);
        Assert.Contains("Test", result);
        Assert.Contains("t@e.com", result);
    }

    [Fact]
    public void JsonExporter_ExportsOrders()
    {
        var exporter = new JsonDataExporter();
        var orders = new List<Order>
        {
            new() { Id = 1, Amount = 50m, Status = OrderStatus.Pending }
        };
        var result = exporter.ExportOrders(orders);
        Assert.Contains("\"Amount\": 50", result);
    }

    [Fact]
    public void XmlExporter_ExportsCustomers()
    {
        var exporter = new XmlDataExporter();
        var customers = new List<Customer>
        {
            new() { Id = 1, Name = "Test", Email = "t@e.com" }
        };
        var result = exporter.ExportCustomers(customers);
        Assert.Contains("<customers>", result);
    }

    [Fact]
    public void XmlExporter_ThrowsForOrders()
    {
        var exporter = new XmlDataExporter();
        Assert.Throws<NotSupportedException>(() =>
            exporter.ExportOrders(new List<Order>()));
    }

    [Fact]
    public void ExporterFactory_CreatesCorrectExporter()
    {
        var factory = new ExporterFactory();
        Assert.Equal("csv", factory.CreateExporter("csv").GetFormatName());
        Assert.Equal("json", factory.CreateExporter(ExportFormat.Json).GetFormatName());
        Assert.Equal("xml", factory.CreateExporter("XML").GetFormatName());
    }
}

public class FeeCalculatorTests
{
    [Fact]
    public void CalculateProcessingFee_CardPayment()
    {
        var calculator = new FeeCalculator();
        var fee = calculator.CalculateProcessingFee(100m, "card");
        Assert.Equal(3.20m, fee);
    }

    [Fact]
    public void CalculateProcessingFee_BankTransfer()
    {
        var calculator = new FeeCalculator();
        var fee = calculator.CalculateProcessingFee(100m, "bank_transfer");
        Assert.Equal(1.00m, fee);
    }

    [Fact]
    public void CalculateCommission_AppliesRate()
    {
        var calculator = new FeeCalculator();
        var commission = calculator.CalculateCommission(1000m, 0.025m);
        Assert.Equal(25.00m, commission);
    }

    [Fact]
    public void CalculateDiscount_PremiumTier()
    {
        var calculator = new FeeCalculator();
        var discount = calculator.CalculateDiscount(200m, "PREMIUM");
        Assert.Equal(10.00m, discount);
    }
}

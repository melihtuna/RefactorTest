using System.Text.Json;
using RefactorTest.Core.Models;

namespace RefactorTest.Core.Exporters;

public class JsonDataExporter : IDataExporter
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public string ExportCustomers(IEnumerable<Customer> customers)
    {
        return JsonSerializer.Serialize(customers, Options);
    }

    public string ExportMerchants(IEnumerable<Merchant> merchants)
    {
        return JsonSerializer.Serialize(merchants, Options);
    }

    public string ExportOrders(IEnumerable<Order> orders)
    {
        return JsonSerializer.Serialize(orders, Options);
    }

    public string ExportPayments(IEnumerable<Payment> payments)
    {
        return JsonSerializer.Serialize(payments, Options);
    }

    public string ExportReport(Report report)
    {
        return JsonSerializer.Serialize(report, Options);
    }

    public byte[] ExportReportAsBinary(Report report)
    {
        return JsonSerializer.SerializeToUtf8Bytes(report, Options);
    }

    public void WriteToFile(string path, string content)
    {
        File.WriteAllText(path, content);
    }

    public string GetFormatName() => "json";

    public bool SupportsStreaming() => true;
}

using System.Text;
using RefactorTest.Core.Models;

namespace RefactorTest.Core.Exporters;

public class CsvDataExporter : IDataExporter
{
    public string ExportCustomers(IEnumerable<Customer> customers)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id,Name,Email,CountryCode,CreatedAt,IsActive,LifetimeSpend");
        foreach (var c in customers)
        {
            sb.AppendLine($"{c.Id},{Escape(c.Name)},{Escape(c.Email)},{c.CountryCode},{c.CreatedAt:O},{c.IsActive},{c.LifetimeSpend}");
        }
        return sb.ToString();
    }

    public string ExportMerchants(IEnumerable<Merchant> merchants)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id,Name,Category,CommissionRate,IsActive,JoinedAt");
        foreach (var m in merchants)
        {
            sb.AppendLine($"{m.Id},{Escape(m.Name)},{Escape(m.Category)},{m.CommissionRate},{m.IsActive},{m.JoinedAt:O}");
        }
        return sb.ToString();
    }

    public string ExportOrders(IEnumerable<Order> orders)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id,CustomerId,MerchantId,Amount,Currency,Status,CreatedAt,CompletedAt,Description");
        foreach (var o in orders)
        {
            sb.AppendLine($"{o.Id},{o.CustomerId},{o.MerchantId},{o.Amount},{o.Currency},{o.Status},{o.CreatedAt:O},{o.CompletedAt:O},{Escape(o.Description)}");
        }
        return sb.ToString();
    }

    public string ExportPayments(IEnumerable<Payment> payments)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id,OrderId,Amount,Currency,Status,PaymentMethod,TransactionRef,ProcessedAt,FeeAmount");
        foreach (var p in payments)
        {
            sb.AppendLine($"{p.Id},{p.OrderId},{p.Amount},{p.Currency},{p.Status},{p.PaymentMethod},{p.TransactionRef},{p.ProcessedAt:O},{p.FeeAmount}");
        }
        return sb.ToString();
    }

    public string ExportReport(Report report)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"ReportId,Type,GeneratedAt,PeriodStart,PeriodEnd,Title,TotalAmount,RecordCount");
        sb.AppendLine($"{report.Id},{report.Type},{report.GeneratedAt:O},{report.PeriodStart:O},{report.PeriodEnd:O},{Escape(report.Title)},{report.TotalAmount},{report.RecordCount}");
        sb.AppendLine("Label,Category,Amount,Count,Metadata");
        foreach (var item in report.LineItems)
        {
            sb.AppendLine($"{Escape(item.Label)},{Escape(item.Category)},{item.Amount},{item.Count},{Escape(item.Metadata)}");
        }
        return sb.ToString();
    }

    public byte[] ExportReportAsBinary(Report report)
    {
        return Encoding.UTF8.GetBytes(ExportReport(report));
    }

    public void WriteToFile(string path, string content)
    {
        File.WriteAllText(path, content);
    }

    public string GetFormatName() => "csv";

    public bool SupportsStreaming() => true;

    private static string Escape(string value)
    {
        if (value.Contains(',') || value.Contains('"'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
        return value;
    }
}

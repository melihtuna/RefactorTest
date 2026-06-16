using System.Text;
using RefactorTest.Core.Models;

namespace RefactorTest.Core.Exporters;

public class XmlDataExporter : IDataExporter
{
    public string ExportCustomers(IEnumerable<Customer> customers)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<customers>");
        foreach (var c in customers)
        {
            sb.AppendLine($"  <customer id=\"{c.Id}\" name=\"{c.Name}\" email=\"{c.Email}\" />");
        }
        sb.AppendLine("</customers>");
        return sb.ToString();
    }

    public string ExportMerchants(IEnumerable<Merchant> merchants)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<merchants>");
        foreach (var m in merchants)
        {
            sb.AppendLine($"  <merchant id=\"{m.Id}\" name=\"{m.Name}\" category=\"{m.Category}\" />");
        }
        sb.AppendLine("</merchants>");
        return sb.ToString();
    }

    public string ExportOrders(IEnumerable<Order> orders)
    {
        throw new NotSupportedException("XML export for orders is not available in this legacy build.");
    }

    public string ExportPayments(IEnumerable<Payment> payments)
    {
        throw new NotSupportedException("XML export for payments is not available in this legacy build.");
    }

    public string ExportReport(Report report)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"<report id=\"{report.Id}\" type=\"{report.Type}\" total=\"{report.TotalAmount}\">");
        foreach (var item in report.LineItems)
        {
            sb.AppendLine($"  <line label=\"{item.Label}\" amount=\"{item.Amount}\" count=\"{item.Count}\" />");
        }
        sb.AppendLine("</report>");
        return sb.ToString();
    }

    public byte[] ExportReportAsBinary(Report report)
    {
        throw new NotSupportedException("Binary XML export is not supported.");
    }

    public void WriteToFile(string path, string content)
    {
        File.WriteAllText(path, content);
    }

    public string GetFormatName() => "xml";

    public bool SupportsStreaming() => false;
}

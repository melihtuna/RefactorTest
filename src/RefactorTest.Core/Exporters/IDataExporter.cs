using RefactorTest.Core.Models;

namespace RefactorTest.Core.Exporters;

public interface IDataExporter
{
    string ExportCustomers(IEnumerable<Customer> customers);
    string ExportMerchants(IEnumerable<Merchant> merchants);
    string ExportOrders(IEnumerable<Order> orders);
    string ExportPayments(IEnumerable<Payment> payments);
    string ExportReport(Report report);
    byte[] ExportReportAsBinary(Report report);
    void WriteToFile(string path, string content);
    string GetFormatName();
    bool SupportsStreaming();
}

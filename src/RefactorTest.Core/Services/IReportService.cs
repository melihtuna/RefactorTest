using RefactorTest.Core.Models;

namespace RefactorTest.Core.Services;

public interface IReportService
{
    Task<Report> GenerateDailySalesReportAsync(DateTime date);
    Task<Report> GenerateMerchantSummaryReportAsync(int merchantId, DateTime start, DateTime end);
    Task<Report> GenerateCustomerActivityReportAsync(int customerId, DateTime start, DateTime end);
    Task<Report> GeneratePaymentReconciliationReportAsync(DateTime start, DateTime end);
    Task<Report> GenerateReportAsync(ReportType type, DateTime start, DateTime end, int? entityId = null);
    Task<List<Report>> GetAllReportsAsync();
    Task<Report?> GetReportByIdAsync(int id);
    string ExportReport(Report report, string format);
    Task<decimal> GetMerchantRevenueAsync(int merchantId, DateTime start, DateTime end);
    Task<int> GetActiveCustomerCountAsync();
    Task<Dictionary<string, decimal>> GetRevenueByCategoryAsync(DateTime start, DateTime end);
}

namespace RefactorTest.Core.Models;

public enum OrderStatus
{
    Pending = 0,
    Confirmed = 1,
    Shipped = 2,
    Completed = 3,
    Cancelled = 4
}

public enum PaymentStatus
{
    Pending = 0,
    Authorized = 1,
    Captured = 2,
    Failed = 3,
    Refunded = 4
}

public enum ReportType
{
    DailySales = 0,
    MerchantSummary = 1,
    CustomerActivity = 2,
    PaymentReconciliation = 3
}

public enum ExportFormat
{
    Csv = 0,
    Json = 1,
    Xml = 2
}

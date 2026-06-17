namespace RefactorTest.Core.Models;

public enum OrderStatus
{
    Pending = 0,
    Completed = 1,
    Cancelled = 2
}

public enum PaymentStatus
{
    Pending = 0,
    Captured = 1,
    Failed = 2
}

public enum ReportType
{
    DailyTotal = 0,
    OrderSummary = 1
}

public class Order
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Description { get; set; } = string.Empty;
}

public class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
    public decimal FeeAmount { get; set; }
    public PaymentStatus Status { get; set; }
    public DateTime ProcessedAt { get; set; }
}

public class SalesReport
{
    public ReportType Type { get; set; }
    public DateTime GeneratedAt { get; set; }
    public decimal TotalAmount { get; set; }
    public int OrderCount { get; set; }
    public string Title { get; set; } = string.Empty;
    public List<string> Lines { get; set; } = new();
}

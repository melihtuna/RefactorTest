namespace RefactorTest.Core.Models;

public class Report
{
    public int Id { get; set; }
    public ReportType Type { get; set; }
    public DateTime GeneratedAt { get; set; }
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    public string Title { get; set; } = string.Empty;
    public List<ReportLineItem> LineItems { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public int RecordCount { get; set; }
}

public class ReportLineItem
{
    public string Label { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int Count { get; set; }
    public string Metadata { get; set; } = string.Empty;
}

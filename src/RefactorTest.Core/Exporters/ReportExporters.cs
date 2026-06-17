using RefactorTest.Core.Models;

namespace RefactorTest.Core.Exporters;

public interface IReportExporter
{
    string ExportSummary(SalesReport report);
    string ExportDetailed(SalesReport report);
    string FormatName { get; }
}

public class CsvReportExporter : IReportExporter
{
    public string FormatName => "csv";

    public string ExportSummary(SalesReport report)
    {
        return $"Title,TotalAmount,OrderCount{Environment.NewLine}{report.Title},{report.TotalAmount},{report.OrderCount}";
    }

    public string ExportDetailed(SalesReport report)
    {
        var lines = string.Join(Environment.NewLine, report.Lines);
        return $"Title,TotalAmount,OrderCount{Environment.NewLine}{report.Title},{report.TotalAmount},{report.OrderCount}{Environment.NewLine}Lines{Environment.NewLine}{lines}";
    }
}

public class JsonReportExporter : IReportExporter
{
    public string FormatName => "json";

    public string ExportSummary(SalesReport report)
    {
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            report.Title,
            report.TotalAmount,
            report.OrderCount
        });
    }

    public string ExportDetailed(SalesReport report)
    {
        throw new NotSupportedException("JSON exporter does not support detailed line export.");
    }
}

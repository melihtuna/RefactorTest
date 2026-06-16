using RefactorTest.Core.Models;

namespace RefactorTest.Core.Exporters;

public class ExporterFactory
{
    public IDataExporter CreateExporter(string format)
    {
        if (format == "csv" || format == "CSV")
        {
            return new CsvDataExporter();
        }
        else if (format == "json" || format == "JSON")
        {
            return new JsonDataExporter();
        }
        else if (format == "xml" || format == "XML")
        {
            return new XmlDataExporter();
        }
        else
        {
            return new CsvDataExporter();
        }
    }

    public IDataExporter CreateExporter(ExportFormat format)
    {
        switch (format)
        {
            case ExportFormat.Csv:
                return new CsvDataExporter();
            case ExportFormat.Json:
                return new JsonDataExporter();
            case ExportFormat.Xml:
                return new XmlDataExporter();
            default:
                return new CsvDataExporter();
        }
    }
}

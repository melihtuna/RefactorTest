using Microsoft.AspNetCore.Mvc;
using RefactorTest.Core.Models;
using RefactorTest.Core.Services;

namespace RefactorTest.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpPost("generate")]
    public async Task<IActionResult> Generate([FromBody] GenerateReportRequest request)
    {
        try
        {
            var report = await _reportService.GenerateAsync(request.Type, request.Date, request.OrderId);
            return Ok(report);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("daily-total")]
    public async Task<IActionResult> GetDailyTotal([FromQuery] DateTime? date)
    {
        var target = date ?? DateTime.UtcNow.Date;
        var total = await _reportService.GetDailyTotalAsync(target);
        return Ok(new { date = target, total });
    }

    [HttpPost("export")]
    public IActionResult Export([FromBody] ExportReportRequest request)
    {
        try
        {
            var content = _reportService.Export(request.Report, request.Format, request.Detailed);
            return Content(content, request.Format.Equals("json", StringComparison.OrdinalIgnoreCase)
                ? "application/json"
                : "text/csv");
        }
        catch (NotSupportedException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

public class GenerateReportRequest
{
    public ReportType Type { get; set; }
    public DateTime? Date { get; set; }
    public int? OrderId { get; set; }
}

public class ExportReportRequest
{
    public SalesReport Report { get; set; } = new();
    public string Format { get; set; } = "csv";
    public bool Detailed { get; set; }
}

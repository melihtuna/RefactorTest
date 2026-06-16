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

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var reports = await _reportService.GetAllReportsAsync();
        return Ok(reports);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var report = await _reportService.GetReportByIdAsync(id);
        if (report == null)
        {
            return NotFound();
        }
        return Ok(report);
    }

    [HttpPost("daily-sales")]
    public async Task<IActionResult> GenerateDailySales([FromBody] DateRangeRequest request)
    {
        var report = await _reportService.GenerateDailySalesReportAsync(request.Date ?? DateTime.UtcNow.Date);
        return Ok(report);
    }

    [HttpPost("merchant-summary")]
    public async Task<IActionResult> GenerateMerchantSummary([FromBody] MerchantReportRequest request)
    {
        try
        {
            var report = await _reportService.GenerateMerchantSummaryReportAsync(
                request.MerchantId, request.Start, request.End);
            return Ok(report);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("customer-activity")]
    public async Task<IActionResult> GenerateCustomerActivity([FromBody] CustomerReportRequest request)
    {
        try
        {
            var report = await _reportService.GenerateCustomerActivityReportAsync(
                request.CustomerId, request.Start, request.End);
            return Ok(report);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("payment-reconciliation")]
    public async Task<IActionResult> GeneratePaymentReconciliation([FromBody] PeriodRequest request)
    {
        var report = await _reportService.GeneratePaymentReconciliationReportAsync(request.Start, request.End);
        return Ok(report);
    }

    [HttpPost("generate")]
    public async Task<IActionResult> Generate([FromBody] GenerateReportRequest request)
    {
        try
        {
            var report = await _reportService.GenerateReportAsync(
                request.Type, request.Start, request.End, request.EntityId);
            return Ok(report);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id:int}/export")]
    public async Task<IActionResult> Export(int id, [FromQuery] string format = "csv")
    {
        var report = await _reportService.GetReportByIdAsync(id);
        if (report == null)
        {
            return NotFound();
        }

        var content = _reportService.ExportReport(report, format);
        var contentType = format.ToLowerInvariant() switch
        {
            "json" => "application/json",
            "xml" => "application/xml",
            _ => "text/csv"
        };

        return Content(content, contentType);
    }

    [HttpGet("revenue-by-category")]
    public async Task<IActionResult> GetRevenueByCategory([FromQuery] DateTime? start, [FromQuery] DateTime? end)
    {
        var periodStart = start ?? DateTime.UtcNow.AddDays(-30);
        var periodEnd = end ?? DateTime.UtcNow;
        var data = await _reportService.GetRevenueByCategoryAsync(periodStart, periodEnd);
        return Ok(data);
    }
}

public class DateRangeRequest
{
    public DateTime? Date { get; set; }
}

public class PeriodRequest
{
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
}

public class MerchantReportRequest : PeriodRequest
{
    public int MerchantId { get; set; }
}

public class CustomerReportRequest : PeriodRequest
{
    public int CustomerId { get; set; }
}

public class GenerateReportRequest : PeriodRequest
{
    public ReportType Type { get; set; }
    public int? EntityId { get; set; }
}

using Microsoft.AspNetCore.Mvc;
using RefactorTest.Core.Services;

namespace RefactorTest.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var payment = await _paymentService.GetPaymentAsync(id);
        if (payment == null)
        {
            return NotFound();
        }
        return Ok(payment);
    }

    [HttpGet("order/{orderId:int}")]
    public async Task<IActionResult> GetByOrder(int orderId)
    {
        var payment = await _paymentService.GetPaymentByOrderAsync(orderId);
        if (payment == null)
        {
            return NotFound();
        }
        return Ok(payment);
    }

    [HttpPost("process")]
    public async Task<IActionResult> Process([FromBody] ProcessPaymentRequest request)
    {
        try
        {
            var payment = await _paymentService.ProcessPaymentForOrderAsync(
                request.OrderId, request.PaymentMethod);
            return Ok(payment);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id:int}/refund")]
    public async Task<IActionResult> Refund(int id)
    {
        try
        {
            var payment = await _paymentService.RefundPaymentAsync(id);
            return Ok(payment);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("revenue")]
    public async Task<IActionResult> GetRevenue([FromQuery] DateTime? start, [FromQuery] DateTime? end)
    {
        var periodStart = start ?? DateTime.UtcNow.AddDays(-30);
        var periodEnd = end ?? DateTime.UtcNow;
        var revenue = await _paymentService.CalculateTotalRevenueAsync(periodStart, periodEnd);
        return Ok(new { start = periodStart, end = periodEnd, revenue });
    }
}

public class ProcessPaymentRequest
{
    public int OrderId { get; set; }
    public string PaymentMethod { get; set; } = "card";
}

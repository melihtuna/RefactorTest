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

    [HttpPost("{orderId:int}/process")]
    public async Task<IActionResult> Process(int orderId)
    {
        try
        {
            var payment = await _paymentService.ProcessPaymentAsync(orderId);
            return Ok(payment);
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("order/{orderId:int}")]
    public async Task<IActionResult> GetByOrder(int orderId)
    {
        var payment = await _paymentService.GetByOrderIdAsync(orderId);
        return payment == null ? NotFound() : Ok(payment);
    }
}

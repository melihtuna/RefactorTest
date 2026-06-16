using Microsoft.AspNetCore.Mvc;
using RefactorTest.Core.Services;

namespace RefactorTest.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MerchantsController : ControllerBase
{
    private readonly IMerchantService _merchantService;

    public MerchantsController(IMerchantService merchantService)
    {
        _merchantService = merchantService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var merchants = await _merchantService.GetAllMerchantsAsync();
        return Ok(merchants);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var merchant = await _merchantService.GetMerchantAsync(id);
        if (merchant == null)
        {
            return NotFound();
        }
        return Ok(merchant);
    }

    [HttpGet("{id:int}/stats")]
    public async Task<IActionResult> GetStats(int id, [FromQuery] DateTime? start, [FromQuery] DateTime? end)
    {
        var periodStart = start ?? DateTime.UtcNow.AddDays(-30);
        var periodEnd = end ?? DateTime.UtcNow;

        try
        {
            var stats = await _merchantService.GetMerchantStatsAsync(id, periodStart, periodEnd);
            return Ok(stats);
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RegisterMerchantRequest request)
    {
        try
        {
            var merchant = await _merchantService.RegisterMerchantAsync(
                request.Name, request.Category, request.CommissionRate);
            return CreatedAtAction(nameof(GetById), new { id = merchant.Id }, merchant);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

public class RegisterMerchantRequest
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal CommissionRate { get; set; }
}

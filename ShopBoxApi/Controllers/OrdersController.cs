using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopBoxApi.DTOs;
using ShopBoxApi.Services;

namespace ShopBoxApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _svc;

    public OrdersController(IOrderService svc)
    {
        _svc = svc;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] OrderCreateDTO dto)
    {
        if (!int.TryParse(User.FindFirst("id")?.Value, out var userId)) return Unauthorized();
        try
        {
            var order = await _svc.CreateOrderAsync(userId, dto);
            return CreatedAtAction(nameof(GetMine), new { }, order);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMine()
    {
        if (!int.TryParse(User.FindFirst("id")?.Value, out var userId)) return Unauthorized();
        var orders = await _svc.GetOrdersByUserAsync(userId);
        return Ok(orders);
    }
}
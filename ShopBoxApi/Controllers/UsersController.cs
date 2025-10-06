using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopBoxApi.DTOs;
using ShopBoxApi.Services;
using System.Security.Claims;

namespace ShopBoxApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _svc;

    public UsersController(IUserService svc)
    {
        _svc = svc;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserRegisterDTO dto)
    {
        try
        {
            var user = await _svc.RegisterAsync(dto);
            return CreatedAtAction(nameof(GetMe), new { id = user.Id }, user);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserLoginDTO dto)
    {
        var token = await _svc.AuthenticateAsync(dto);
        if (token == null) return Unauthorized(new { error = "Invalid credentials" });
        return Ok(new { token });
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        if (!int.TryParse(User.FindFirst("id")?.Value, out var id)) return Unauthorized();
        var u = await _svc.GetByIdAsync(id);
        return u == null ? NotFound() : Ok(u);
    }
}
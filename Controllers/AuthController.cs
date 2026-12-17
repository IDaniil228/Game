using Microsoft.AspNetCore.Mvc;
using Game.DTOs.Auth;
using Game.Services;

namespace Game.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var result = await _auth.RegisterAsync(dto);
        return result == null ? Conflict("User with this email or username already exists") : Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var result = await _auth.LoginAsync(dto);
        return result == null ? Unauthorized("Invalid login or password") : Ok(result);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshDto dto)
    {
        var result = await _auth.RefreshAsync(dto.RefreshToken);
        return result == null ? Unauthorized("Invalid or expired refresh token") : Ok(result);
    }
}
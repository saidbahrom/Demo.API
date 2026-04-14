using Demo.API.Models;
using Demo.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Demo.API.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<string>>> Register(RegisterDto dto)
    {
        await _authService.Register(dto);

        return Ok(ApiResponse<string>.Success("User registered successfully"));
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<string>>> Login(LoginDto dto)
    {
        var (token, refreshToken) = await _authService.Login(dto);

        return Ok(ApiResponse<string>.Success(token, "Login successful"));
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<ApiResponse<string>>> Refresh(RefreshRequestDto dto)
    {
        var tokens = await _authService.Refresh(dto.RefreshToken);

        return Ok(ApiResponse<object>.Success(tokens));
    }

    [HttpPost("logout")]
    public async Task<ActionResult<ApiResponse<string>>> Logout(LogoutRequestDto dto)
    {
        await _authService.Logout(dto.RefreshToken);

        return Ok(ApiResponse<string>.Success("Logout successful"));
    }
}
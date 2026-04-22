namespace jwt_auth_starter_kit.API.Controllers;

using jwt_auth_starter_kit.Application.DTOs;
using jwt_auth_starter_kit.Application.Interfaces;
using jwt_auth_starter_kit.API.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto request)
    {
        _logger.LogInformation("Registration requested for username: {Username}", request.Username);

        var response = await _authService.RegisterAsync(request);
        if (!response.Success)
        {
            _logger.LogWarning("Registration failed for username: {Username}", request.Username);

            return BadRequest(new ApiErrorResponse
            {
                Message = "Registration failed.",
                Errors = response.Errors ?? new List<string>()
            });
        }

        _logger.LogInformation("Registration succeeded for username: {Username}", request.Username);
        return Ok(response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto request)
    {
        _logger.LogInformation("Login requested for username: {Username}", request.Username);

        var response = await _authService.LoginAsync(request);
        if (!response.Success)
        {
            _logger.LogWarning("Login failed for username: {Username}", request.Username);

            return Unauthorized(new ApiErrorResponse
            {
                Message = "Login failed.",
                Errors = response.Errors ?? new List<string>()
            });
        }

        _logger.LogInformation("Login succeeded for username: {Username}", request.Username);
        return Ok(response);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken([FromBody] TokenRequestDto request)
    {
        _logger.LogInformation("Refresh token requested");

        var response = await _authService.RefreshTokenAsync(request);
        if (!response.Success)
        {
            _logger.LogWarning("Refresh token request failed");

            return Unauthorized(new ApiErrorResponse
            {
                Message = "Token refresh failed.",
                Errors = response.Errors ?? new List<string>()
            });
        }

        _logger.LogInformation("Refresh token request succeeded");
        return Ok(response);
    }
}

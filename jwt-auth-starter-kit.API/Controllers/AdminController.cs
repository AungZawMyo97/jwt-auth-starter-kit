namespace jwt_auth_starter_kit.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;

/// <summary>
/// Example endpoints protected by role-based authorization.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly ILogger<AdminController> _logger;

    public AdminController(ILogger<AdminController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Example admin-only endpoint.
    /// </summary>
    [HttpGet("dashboard")]
    public IActionResult GetDashboard()
    {
        _logger.LogInformation("Admin dashboard accessed by {Username}", User.FindFirst(JwtRegisteredClaimNames.UniqueName)?.Value);

        return Ok(new
        {
            Message = "You have access to the admin dashboard.",
            User = User.FindFirst(JwtRegisteredClaimNames.UniqueName)?.Value,
            Roles = User.Claims
                .Where(claim => claim.Type == System.Security.Claims.ClaimTypes.Role)
                .Select(claim => claim.Value)
                .Distinct()
        });
    }
}

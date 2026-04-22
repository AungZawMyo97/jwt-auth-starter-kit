namespace jwt_auth_starter_kit.Application.DTOs;

public class RegisterDto
{
    public required string Username { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    public string? FullName { get; set; }
}

public class LoginDto
{
    public required string Username { get; set; }
    public required string Password { get; set; }
}

public class TokenRequestDto
{
    public required string Token { get; set; }
    public required string RefreshToken { get; set; }
}

public class AuthResponseDto
{
    public string? Token { get; set; }
    public string? RefreshToken { get; set; }
    public List<string> Roles { get; set; } = new();
    public bool Success { get; set; }
    public List<string>? Errors { get; set; }
}

namespace jwt_auth_starter_kit.Application.DTOs;

/// <summary>
/// DTO for creating a new user.
/// </summary>
public class CreateUserDto
{
    /// <summary>
    /// User's unique username.
    /// </summary>
    public required string Username { get; set; }

    /// <summary>
    /// User's email address.
    /// </summary>
    public required string Email { get; set; }

    /// <summary>
    /// User's full name.
    /// </summary>
    public string? FullName { get; set; }

    /// <summary>
    /// User's plaintext password (will be hashed by the service).
    /// </summary>
    public required string Password { get; set; }

    /// <summary>
    /// Optional user phone number.
    /// </summary>
    public string? PhoneNumber { get; set; }
}

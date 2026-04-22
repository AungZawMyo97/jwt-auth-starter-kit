namespace jwt_auth_starter_kit.Application.DTOs;

/// <summary>
/// DTO for returning user information in API responses.
/// Excludes sensitive data like password hashes.
/// </summary>
public class UserDto
{
    /// <summary>
    /// Unique identifier for the user.
    /// </summary>
    public int Id { get; set; }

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
    /// Indicates whether the user account is active.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// User's email verification status.
    /// </summary>
    public bool EmailConfirmed { get; set; }

    /// <summary>
    /// Optional user phone number.
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Last login timestamp in UTC.
    /// </summary>
    public DateTime? LastLoginAt { get; set; }

    /// <summary>
    /// Creation timestamp in UTC.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last modification timestamp in UTC.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Roles assigned to the user.
    /// </summary>
    public List<string> Roles { get; set; } = new();
}

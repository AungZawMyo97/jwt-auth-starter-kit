namespace jwt_auth_starter_kit.Domain.Entities;

using jwt_auth_starter_kit.Domain.Base;

/// <summary>
/// User entity representing a system user.
/// This is an example entity demonstrating the clean architecture pattern.
/// </summary>
public class User : AuditableEntity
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
    /// Hashed password (not the plaintext password).
    /// </summary>
    public required string PasswordHash { get; set; }

    /// <summary>
    /// Indicates whether the user account is active.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// User's email verification status.
    /// </summary>
    public bool EmailConfirmed { get; set; } = false;

    /// <summary>
    /// Optional user phone number.
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Last login timestamp in UTC.
    /// </summary>
    public DateTime? LastLoginAt { get; set; }

    /// <summary>
    /// Navigation property for user's refresh tokens.
    /// </summary>
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    /// <summary>
    /// Navigation property for the user's assigned roles.
    /// </summary>
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}

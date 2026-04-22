namespace jwt_auth_starter_kit.Application.DTOs;

/// <summary>
/// DTO for updating an existing user.
/// </summary>
public class UpdateUserDto
{
    /// <summary>
    /// User's full name.
    /// </summary>
    public string? FullName { get; set; }

    /// <summary>
    /// User's email address.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Optional user phone number.
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Indicates whether the user account is active.
    /// </summary>
    public bool? IsActive { get; set; }
}

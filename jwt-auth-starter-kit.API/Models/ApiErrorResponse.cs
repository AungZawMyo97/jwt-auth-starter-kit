namespace jwt_auth_starter_kit.API.Models;

using System.Text.Json.Serialization;

/// <summary>
/// Standard API error response payload.
/// </summary>
public class ApiErrorResponse
{
    /// <summary>
    /// Indicates the request failed.
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; set; } = false;

    /// <summary>
    /// High-level error message.
    /// </summary>
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Detailed validation or domain errors.
    /// </summary>
    [JsonPropertyName("errors")]
    public List<string> Errors { get; set; } = new();
}

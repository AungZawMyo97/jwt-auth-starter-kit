namespace jwt_auth_starter_kit.API.Controllers;

using Microsoft.AspNetCore.Mvc;
using jwt_auth_starter_kit.Application.DTOs;
using jwt_auth_starter_kit.Application.Interfaces;
using jwt_auth_starter_kit.API.Models;

/// <summary>
/// User API controller.
/// Provides endpoints for user management operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Create a new user.
    /// </summary>
    /// <param name="createUserDto">User creation data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The created user</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(UserDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserDto>> CreateUser(
        [FromBody] CreateUserDto createUserDto,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating new user: {Username}", createUserDto.Username);

        var user = await _userService.CreateUserAsync(createUserDto, cancellationToken);

        return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user);
    }

    /// <summary>
    /// Get user by ID.
    /// </summary>
    /// <param name="id">User ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The user</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserDto))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> GetUserById(
        int id,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting user with ID: {UserId}", id);

        var user = await _userService.GetUserByIdAsync(id, cancellationToken);

        if (user == null)
            return NotFound(new ApiErrorResponse
            {
                Message = "Resource not found.",
                Errors = new List<string> { $"User with ID {id} not found." }
            });

        return Ok(user);
    }

    /// <summary>
    /// Get user by username.
    /// </summary>
    /// <param name="username">Username</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The user</returns>
    [HttpGet("username/{username}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserDto))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> GetUserByUsername(
        string username,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting user with username: {Username}", username);

        var user = await _userService.GetUserByUsernameAsync(username, cancellationToken);

        if (user == null)
            return NotFound(new ApiErrorResponse
            {
                Message = "Resource not found.",
                Errors = new List<string> { $"User '{username}' not found." }
            });

        return Ok(user);
    }

    /// <summary>
    /// Get all users.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of all users</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<UserDto>))]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAllUsers(
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting all users");

        var users = await _userService.GetAllUsersAsync(cancellationToken);

        return Ok(users);
    }

    /// <summary>
    /// Update a user.
    /// </summary>
    /// <param name="id">User ID</param>
    /// <param name="updateUserDto">User update data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated user</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> UpdateUser(
        int id,
        [FromBody] UpdateUserDto updateUserDto,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating user with ID: {UserId}", id);

        var user = await _userService.UpdateUserAsync(id, updateUserDto, cancellationToken);
        return Ok(user);
    }

    /// <summary>
    /// Delete a user.
    /// </summary>
    /// <param name="id">User ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteUser(
        int id,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Deleting user with ID: {UserId}", id);

        var result = await _userService.DeleteUserAsync(id, cancellationToken);

        if (!result)
            return NotFound(new ApiErrorResponse
            {
                Message = "Resource not found.",
                Errors = new List<string> { $"User with ID {id} not found." }
            });

        return NoContent();
    }

    /// <summary>
    /// Check if username is available.
    /// </summary>
    /// <param name="username">Username to check</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Availability status</returns>
    [HttpGet("check-username/{username}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AvailabilityResponse))]
    public async Task<ActionResult<AvailabilityResponse>> CheckUsernameAvailability(
        string username,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Checking username availability: {Username}", username);

        var isAvailable = await _userService.IsUsernameAvailableAsync(username, cancellationToken);

        return Ok(new AvailabilityResponse
        {
            Value = username,
            IsAvailable = isAvailable
        });
    }

    /// <summary>
    /// Check if email is available.
    /// </summary>
    /// <param name="email">Email to check</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Availability status</returns>
    [HttpGet("check-email/{email}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AvailabilityResponse))]
    public async Task<ActionResult<AvailabilityResponse>> CheckEmailAvailability(
        string email,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Checking email availability: {Email}", email);

        var isAvailable = await _userService.IsEmailAvailableAsync(email, cancellationToken);

        return Ok(new AvailabilityResponse
        {
            Value = email,
            IsAvailable = isAvailable
        });
    }
}

/// <summary>
/// Availability check response model.
/// </summary>
public class AvailabilityResponse
{
    /// <summary>
    /// The checked value.
    /// </summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// Whether the value is available.
    /// </summary>
    public bool IsAvailable { get; set; }
}

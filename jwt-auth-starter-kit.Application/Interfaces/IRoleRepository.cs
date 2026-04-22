namespace jwt_auth_starter_kit.Application.Interfaces;

using jwt_auth_starter_kit.Domain.Entities;

/// <summary>
/// Repository contract for role data access operations.
/// </summary>
public interface IRoleRepository
{
    /// <summary>
    /// Get a role by ID.
    /// </summary>
    Task<Role?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get a role by name.
    /// </summary>
    Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get all roles.
    /// </summary>
    Task<IEnumerable<Role>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a new role.
    /// </summary>
    Task<Role> AddAsync(Role role, CancellationToken cancellationToken = default);
}

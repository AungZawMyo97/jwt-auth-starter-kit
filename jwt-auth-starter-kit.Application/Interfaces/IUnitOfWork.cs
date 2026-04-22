namespace jwt_auth_starter_kit.Application.Interfaces;

/// <summary>
/// Service interface for database unit of work operations.
/// Manages transaction scope for multiple repository operations.
/// </summary>
public interface IUnitOfWork : IAsyncDisposable
{
    /// <summary>
    /// User repository instance.
    /// </summary>
    IUserRepository Users { get; }

    /// <summary>
    /// RefreshToken repository instance.
    /// </summary>
    IRefreshTokenRepository RefreshTokens { get; }

    /// <summary>
    /// Role repository instance.
    /// </summary>
    IRoleRepository Roles { get; }

    /// <summary>
    /// Save all changes to the database within a transaction.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Begin a new transaction.
    /// </summary>
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Commit the current transaction.
    /// </summary>
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Rollback the current transaction.
    /// </summary>
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}

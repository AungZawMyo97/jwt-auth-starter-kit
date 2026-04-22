namespace jwt_auth_starter_kit.Application.Interfaces;

using jwt_auth_starter_kit.Application.DTOs;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto request, CancellationToken cancellationToken = default);
    Task<AuthResponseDto> LoginAsync(LoginDto request, CancellationToken cancellationToken = default);
    Task<AuthResponseDto> RefreshTokenAsync(TokenRequestDto request, CancellationToken cancellationToken = default);
}

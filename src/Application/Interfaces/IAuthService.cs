using Application.DTOs;

namespace Application.Interfaces;

public interface IAuthService
{
    Task<TokenDto> RegisterAsync(RegisterDto registerDto, CancellationToken cancellationToken = default);
    Task<TokenDto> LoginAsync(LoginDto loginDto, CancellationToken cancellationToken = default);
    Task<TokenDto> RefreshTokenAsync(RefreshTokenDto tokenDto, CancellationToken cancellationToken = default);
}

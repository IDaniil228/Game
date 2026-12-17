using Game.DTOs.Auth;

namespace Game.Services;

public interface IAuthService
{
    Task<TokenPairDto?> RegisterAsync(RegisterDto dto);
    Task<TokenPairDto?> LoginAsync(LoginDto dto);
    Task<TokenPairDto?> RefreshAsync(string refreshToken);
}

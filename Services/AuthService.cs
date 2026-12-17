using Game.DTOs.Auth;
using Game.Models;
using Game.Repositories;

namespace Game.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly ITokenService _tokens;

    public AuthService(IUnitOfWork uow, ITokenService tokens)
    {
        _uow = uow;
        _tokens = tokens;
    }

    public async Task<TokenPairDto?> RegisterAsync(RegisterDto dto)
    {
        var exists = await _uow.Users.FirstOrDefaultAsync(u =>
            u.Email == dto.Email || u.Username == dto.Username);
        if (exists != null) return null;

        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password) 
        };
        await _uow.Users.AddAsync(user);

        var refresh = _tokens.GenerateRefreshToken(user.Id);
        await _uow.RefreshTokens.AddAsync(refresh);
        await _uow.SaveChangesAsync();

        return new TokenPairDto(_tokens.GenerateAccessToken(user), refresh.Token);
    }

    public async Task<TokenPairDto?> LoginAsync(LoginDto dto)
    {
        var user = await _uow.Users.FirstOrDefaultAsync(u =>
            u.Email == dto.EmailOrUsername || u.Username == dto.EmailOrUsername);

        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return null;

        var refresh = _tokens.GenerateRefreshToken(user.Id);
        await _uow.RefreshTokens.AddAsync(refresh);
        await _uow.SaveChangesAsync();

        return new TokenPairDto(_tokens.GenerateAccessToken(user), refresh.Token);
    }

    public async Task<TokenPairDto?> RefreshAsync(string refreshToken)
    {
        var token = await _uow.RefreshTokens.FirstOrDefaultAsync(t => t.Token == refreshToken);
        if (token == null || !token.IsActive) return null;

        var user = await _uow.Users.GetByIdAsync(token.UserId);
        if (user == null) return null;

        token.RevokedAt = DateTime.UtcNow;

        var newRefresh = _tokens.GenerateRefreshToken(user.Id);
        await _uow.RefreshTokens.AddAsync(newRefresh);
        await _uow.SaveChangesAsync();

        return new TokenPairDto(_tokens.GenerateAccessToken(user), newRefresh.Token);
    }
}
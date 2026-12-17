using Game.DTOs.Game;

namespace Game.Services;

public interface IGameService
{
    Task<GameDto?> CreateAsync(Guid userId);
    Task<GameDto?> JoinAsync(Guid gameId, Guid userId);
    Task<GameDto?> GetAsync(Guid gameId);
    Task<IEnumerable<GameDto>> GetActiveAsync();
    Task<(GameDto? game, string? error)> MakeMoveAsync(Guid gameId, Guid userId, int position);
}
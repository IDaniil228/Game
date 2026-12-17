using Game.Models;

namespace Game.Repositories.Specific;

public interface IGamesRepository : IRepository<Games>
{
    Task<Games?> GetWithPlayersAndMovesAsync(Guid id);
}
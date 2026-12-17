using Game.Models;
using Game.Repositories.Specific;

namespace Game.Repositories;

public interface IUnitOfWork : IDisposable
{
    IRepository<User> Users { get; }
    IRepository<Move> Moves { get; }
    IRepository<RefreshToken> RefreshTokens { get; }
    IGamesRepository Games { get; }

    Task<int> SaveChangesAsync();
}
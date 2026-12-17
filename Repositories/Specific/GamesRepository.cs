using Microsoft.EntityFrameworkCore;
using Game.Models;
using Game.Data;

namespace Game.Repositories.Specific;

public class GamesRepository : Repository<Games>, IGamesRepository
{
    public GamesRepository(AppDbContext db) : base(db) { }

    public override Task<Games?> GetByIdAsync(Guid id) =>
    _db.Games
        .Include(g => g.PlayerX)
        .Include(g => g.PlayerO)
        .FirstOrDefaultAsync(g => g.Id == id);

    public Task<Games?> GetWithPlayersAndMovesAsync(Guid id) =>
        _db.Games
            .Include(g => g.PlayerX)
            .Include(g => g.PlayerO)
            .Include(g => g.Moves)
            .FirstOrDefaultAsync(g => g.Id == id);
}
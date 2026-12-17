using Game.Data;
using Game.Models;
using Game.Repositories.Specific;

namespace Game.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;

    private IRepository<User>? _users;
    private IRepository<Move>? _moves;
    private IRepository<RefreshToken>? _tokens;
    private IGamesRepository? _games;

    public UnitOfWork(AppDbContext db) => _db = db;

    public IRepository<User> Users => _users ??= new Repository<User>(_db);
    public IRepository<Move> Moves => _moves ??= new Repository<Move>(_db);
    public IRepository<RefreshToken> RefreshTokens => _tokens ??= new Repository<RefreshToken>(_db);
    public IGamesRepository Games => _games ??= new GamesRepository(_db);

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
    public void Dispose() => _db.Dispose();
}
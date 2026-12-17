using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Game.Data;

namespace Game.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext _db;
    protected readonly DbSet<T> _set;

    public Repository(AppDbContext db)
    {
        _db = db;
        _set = db.Set<T>();
    }

    public virtual Task<T?> GetByIdAsync(Guid id) => _set.FindAsync(id).AsTask();

    public async Task<IEnumerable<T>> GetAllAsync() => await _set.ToListAsync();

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> p)
        => await _set.Where(p).ToListAsync();

    public Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> p)
        => _set.FirstOrDefaultAsync(p);

    public Task AddAsync(T entity) => _set.AddAsync(entity).AsTask();

    public void Update(T entity) => _set.Update(entity);

    public void Remove(T entity) => _set.Remove(entity);
}
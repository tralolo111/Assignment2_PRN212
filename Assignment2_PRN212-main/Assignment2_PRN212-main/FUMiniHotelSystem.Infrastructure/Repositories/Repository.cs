using FUMiniHotelSystem.Application.Abstractions;
using FUMiniHotelSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace FUMiniHotelSystem.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly FUMiniHotelDbContext _db;
    protected readonly DbSet<T> _set;

    public Repository(FUMiniHotelDbContext db)
    {
        _db = db;
        _set = _db.Set<T>();
    }

    public async Task AddAsync(T entity) => await _set.AddAsync(entity);

    public async Task<List<T>> GetAllAsync() => await _set.ToListAsync();

    public async Task<T?> GetByIdAsync(object id) => await _set.FindAsync(id);

    public void Remove(T entity) => _set.Remove(entity);

    public void Update(T entity) => _set.Update(entity);

    public async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate) => await _set.Where(predicate).ToListAsync();
}

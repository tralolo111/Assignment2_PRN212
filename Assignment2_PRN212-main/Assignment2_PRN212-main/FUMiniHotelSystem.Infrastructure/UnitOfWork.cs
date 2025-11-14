using FUMiniHotelSystem.Application.Abstractions;
using FUMiniHotelSystem.Infrastructure.Data;

namespace FUMiniHotelSystem.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly FUMiniHotelDbContext _db;
    public UnitOfWork(FUMiniHotelDbContext db) => _db = db;
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => _db.SaveChangesAsync(cancellationToken);
}

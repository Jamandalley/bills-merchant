using System.Linq.Expressions;
using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Infrastructure.Persistence.Factory;
using Microsoft.EntityFrameworkCore;

namespace BillsMerchant.Infrastructure.Repositories;

public class GenericRepository<T>(MerchantsDbContext ctx) : IGenericRepository<T>
    where T : class
{
    private readonly MerchantsDbContext _ctx = ctx;
    private readonly DbSet<T> _db = ctx.Set<T>();

    public async Task<T?> GetAsync(Guid id, CancellationToken ct)
        => await _db.FindAsync(new object[] { id }, ct);

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct)
        => await _db.ToListAsync(ct);

    public async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken ct)
        => await _db.Where(predicate).ToListAsync(ct);

    public async Task AddAsync(T entity, CancellationToken ct)
        => await _db.AddAsync(entity, ct);

    public void Update(T entity) => _db.Update(entity);
    public void Remove(T entity) => _db.Remove(entity);
}
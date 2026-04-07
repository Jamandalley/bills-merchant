using System.Linq.Expressions;

namespace BillsMerchant.Application.Abstractions.Repositories;

public interface IGenericRepository<T> where T : class
{
    Task<T?> GetAsync(Guid id, CancellationToken ct);

    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct);

    Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken ct);

    Task AddAsync(T entity, CancellationToken ct);

    void Update(T entity);

    void Remove(T entity);
}
using Microsoft.EntityFrameworkCore;

namespace BillsMerchant.Application.Abstractions;

public interface IUnitOfWork
{
    Task ExecuteAsync(Func<Task> action, CancellationToken ct);
    DbContext DbContext { get; }
}
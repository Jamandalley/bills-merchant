using BillsMerchant.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace BillsMerchant.Infrastructure.Persistence.Factory;

public sealed class UnitOfWork(MerchantsDbContext ctx) : IUnitOfWork
{
    private readonly MerchantsDbContext _ctx = ctx;

    // Expose DbContext publicly if needed
    public DbContext DbContext => _ctx;
    public async Task ExecuteAsync(Func<Task> action, CancellationToken ct = default)
    {
        var strategy = _ctx.Database.CreateExecutionStrategy();

        await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await _ctx.Database.BeginTransactionAsync(ct);

            await action();

            await _ctx.SaveChangesAsync(ct);

            await tx.CommitAsync(ct);
        });
    }
}
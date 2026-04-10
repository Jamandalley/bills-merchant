using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Persistence.Factory;
using BillsMerchant.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace BillsMerchant.Infrastructure.Repositories;

public class TransactionEventRepository(MerchantsDbContext db) : GenericRepository<TransactionEvent>(db), ITransactionEventRepository
{
    private readonly MerchantsDbContext _db = db;

    public async Task<List<TransactionEvent>> GetFilteredAsync(TransactionEventFilterRequest filter, CancellationToken ct)
    {
        return await _db.TransactionEvents
            .AsNoTracking()
            .Where(x =>
                (filter.BillPaymentId == null || x.BillPaymentId == filter.BillPaymentId) &&
                (filter.EventType == null || x.EventType == filter.EventType) &&
                (filter.OldStatus == null || x.OldStatus == filter.OldStatus) &&
                (filter.NewStatus == null || x.NewStatus == filter.NewStatus) &&
                (filter.Source == null || x.Source == filter.Source))
            .OrderByDescending(x => x.OccurredAt)
            .ToListAsync(ct);
    }
}

using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Persistence.Factory;
using BillsMerchant.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace BillsMerchant.Infrastructure.Repositories;

public class BillPaymentRepository(MerchantsDbContext db) : GenericRepository<BillPayment>(db), IBillPaymentRepository
{
    private readonly MerchantsDbContext _db = db;

    public async Task<List<BillPayment>> GetFilteredAsync(BillPaymentFilterRequest filter, CancellationToken ct)
    {
        return await _db.BillPayments
            .AsNoTracking()
            .Where(x =>
                (filter.TenantId == null || x.TenantId == filter.TenantId) &&
                (filter.BillerId == null || x.BillerId == filter.BillerId) &&
                (filter.CustomerId == null || x.CustomerId == filter.CustomerId) &&
                (filter.Reference == null || x.Reference == filter.Reference) &&
                (filter.Status == null || x.Status == filter.Status) &&
                (filter.Channel == null || x.Channel == filter.Channel))
            .OrderBy(x => x.InitiatedAt)
            .ToListAsync(ct);
    }

    public Task<bool> ReferenceExistsAsync(string reference, CancellationToken ct)
        => _db.BillPayments.AnyAsync(x => x.Reference == reference, ct);

    public Task<bool> ReferenceExistsAsync(Guid excludingId, string reference, CancellationToken ct)
        => _db.BillPayments.AnyAsync(x => x.Id != excludingId && x.Reference == reference, ct);
}

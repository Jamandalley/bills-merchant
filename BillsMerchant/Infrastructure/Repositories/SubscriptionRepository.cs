using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Persistence.Factory;
using BillsMerchant.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace BillsMerchant.Infrastructure.Repositories;

public class SubscriptionRepository(MerchantsDbContext db) : GenericRepository<Subscription>(db), ISubscriptionRepository
{
    private readonly MerchantsDbContext _db = db;

    public async Task<List<Subscription>> GetFilteredAsync(SubscriptionFilterRequest filter, CancellationToken ct)
    {
        return await _db.Subscriptions
            .AsNoTracking()
            .Where(x =>
                (filter.TenantId == null || x.TenantId == filter.TenantId) &&
                (filter.PlanId == null || x.PlanId == filter.PlanId) &&
                (filter.Status == null || x.Status == filter.Status) &&
                (filter.BillingCycle == null || x.BillingCycle == filter.BillingCycle))
            .OrderBy(x => x.StartDate)
            .ToListAsync(ct);
    }
}

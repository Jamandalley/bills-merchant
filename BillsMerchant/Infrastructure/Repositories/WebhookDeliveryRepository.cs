using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Persistence.Factory;
using BillsMerchant.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace BillsMerchant.Infrastructure.Repositories;

public class WebhookDeliveryRepository(MerchantsDbContext db) : GenericRepository<WebhookDelivery>(db), IWebhookDeliveryRepository
{
    private readonly MerchantsDbContext _db = db;

    public async Task<List<WebhookDelivery>> GetFilteredAsync(WebhookDeliveryFilterRequest filter, CancellationToken ct)
    {
        return await _db.WebhookDeliveries
            .AsNoTracking()
            .Where(x =>
                (filter.TenantId == null || x.TenantId == filter.TenantId) &&
                (filter.BillPaymentId == null || x.BillPaymentId == filter.BillPaymentId) &&
                (filter.EventType == null || x.EventType == filter.EventType) &&
                (filter.StatusCode == null || x.StatusCode == filter.StatusCode))
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(ct);
    }
}

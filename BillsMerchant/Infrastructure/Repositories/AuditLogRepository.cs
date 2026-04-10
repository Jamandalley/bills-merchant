using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Persistence.Factory;
using BillsMerchant.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace BillsMerchant.Infrastructure.Repositories;

public class AuditLogRepository(MerchantsDbContext db) : GenericRepository<AuditLog>(db), IAuditLogRepository
{
    private readonly MerchantsDbContext _db = db;

    public async Task<List<AuditLog>> GetFilteredAsync(AuditLogFilterRequest filter, CancellationToken ct)
    {
        return await _db.AuditLogs
            .AsNoTracking()
            .Where(x =>
                (filter.TenantId == null || x.TenantId == filter.TenantId) &&
                (filter.UserId == null || x.UserId == filter.UserId) &&
                (filter.Action == null || x.Action == filter.Action) &&
                (filter.Resource == null || x.Resource == filter.Resource))
            .OrderByDescending(x => x.OccurredAt)
            .ToListAsync(ct);
    }
}

using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Persistence.Factory;
using BillsMerchant.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace BillsMerchant.Infrastructure.Repositories;

public class BillerRepository(MerchantsDbContext db): GenericRepository<Biller>(db), IBillerRepository
{
     private readonly MerchantsDbContext _db = db;
        
        public async Task<List<Biller>> GetFilteredAsync(BillerFilterRequest filter, CancellationToken ct)
        {
            return await _db.Billers
                .AsNoTracking()
                .Where(lp =>
                    (filter.TenantId == null || lp.TenantId == filter.TenantId) &&
                    (filter.Name == null || lp.Name == filter.Name) &&
                    (filter.Category == null || lp.Category == filter.Category) &&
                    (filter.ProviderCode == null || lp.ProviderCode == filter.ProviderCode))
                .OrderBy(lp => lp.CreatedAt)
                .ToListAsync(ct);
        }

        public Task<bool> NameExistsAsync(Guid tenantId, string name, CancellationToken ct)
            => _db.Billers.AnyAsync(x => x.TenantId == tenantId && x.Name == name, ct);

        public Task<bool> ProviderCodeExistsAsync(Guid tenantId, string providerCode, CancellationToken ct)
            => _db.Billers.AnyAsync(x => x.TenantId == tenantId && x.ProviderCode == providerCode, ct);
}

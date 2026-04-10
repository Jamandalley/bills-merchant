using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Persistence.Factory;
using BillsMerchant.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace BillsMerchant.Infrastructure.Repositories;

public class TenantRepository(MerchantsDbContext db): GenericRepository<Tenant>(db), ITenantRepository
{
        private readonly MerchantsDbContext _db = db;

        public async Task<List<Tenant>> GetFilteredAsync(TenantFilterRequest filter, CancellationToken ct)
        {
            return await _db.Tenants
                .AsNoTracking()
                .Where(lp =>
                    (filter.BusinessName == null || lp.BusinessName.Contains(filter.BusinessName)) &&
                    (filter.Slug == null || lp.Slug == filter.Slug) &&
                    (filter.Status == null || lp.Status == filter.Status) &&
                    (filter.PlanId == null || lp.PlanId == filter.PlanId) &&
                    (filter.ContactEmail == null || lp.ContactEmail == filter.ContactEmail) &&
                    (filter.PhoneNumber == null || lp.PhoneNumber == filter.PhoneNumber)) 
                .OrderBy(lp => lp.CreatedAt)
                .ToListAsync(ct);
        }

        public Task<bool> SlugExistsAsync(string slug, CancellationToken ct)
            => _db.Tenants.AnyAsync(x => x.Slug == slug, ct);

        public Task<bool> ContactEmailExistsAsync(string contactEmail, CancellationToken ct)
            => _db.Tenants.AnyAsync(x => x.ContactEmail == contactEmail, ct);
}

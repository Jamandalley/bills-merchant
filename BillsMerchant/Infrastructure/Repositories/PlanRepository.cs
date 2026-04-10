using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Persistence.Factory;
using BillsMerchant.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace BillsMerchant.Infrastructure.Repositories;

public class PlanRepository(MerchantsDbContext db): GenericRepository<Plan>(db), IPlanRepository
{
    private readonly MerchantsDbContext _db = db;
    
    public async Task<List<Plan>> GetFilteredAsync(PlanFilterRequest filter, CancellationToken ct)
    {
        return await _db.Plans
            .AsNoTracking()
            .Where(lp =>
                (filter.Name == null || lp.Name == filter.Name) &&
                (filter.Features == null || lp.Features == filter.Features))
            .OrderBy(lp => lp.CreatedAt)
            .ToListAsync(ct);
    }

    public Task<bool> NameExistsAsync(string name, CancellationToken ct)
        => _db.Plans.AnyAsync(x => x.Name == name, ct);
}

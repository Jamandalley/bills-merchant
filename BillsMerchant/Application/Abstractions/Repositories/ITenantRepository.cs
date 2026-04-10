using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Application.Abstractions.Repositories;

public interface ITenantRepository : IGenericRepository<Tenant>
{
    Task<List<Tenant>> GetFilteredAsync(TenantFilterRequest filter, CancellationToken ct);
    Task<bool> SlugExistsAsync(string slug, CancellationToken ct);
    Task<bool> ContactEmailExistsAsync(string contactEmail, CancellationToken ct);
}

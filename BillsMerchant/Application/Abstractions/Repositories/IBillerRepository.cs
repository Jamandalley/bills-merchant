using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Application.Abstractions.Repositories;

public interface IBillerRepository : IGenericRepository<Biller>
{
    Task<List<Biller>> GetFilteredAsync(BillerFilterRequest filter, CancellationToken ct);
    Task<bool> NameExistsAsync(Guid tenantId, string name, CancellationToken ct);
    Task<bool> ProviderCodeExistsAsync(Guid tenantId, string providerCode, CancellationToken ct);
}

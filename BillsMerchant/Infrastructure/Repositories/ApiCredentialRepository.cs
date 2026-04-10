using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Persistence.Factory;
using BillsMerchant.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace BillsMerchant.Infrastructure.Repositories;

public class ApiCredentialRepository(MerchantsDbContext db) : GenericRepository<ApiCredential>(db), IApiCredentialRepository
{
    private readonly MerchantsDbContext _db = db;

    public async Task<List<ApiCredential>> GetFilteredAsync(ApiCredentialFilterRequest filter, CancellationToken ct)
    {
        return await _db.ApiCredentials
            .AsNoTracking()
            .Where(x =>
                (filter.TenantId == null || x.TenantId == filter.TenantId) &&
                (filter.Label == null || x.Label == filter.Label) &&
                (filter.ApiKey == null || x.ApiKey == filter.ApiKey) &&
                (filter.Environment == null || x.Environment == filter.Environment) &&
                (filter.IsActive == null || x.IsActive == filter.IsActive))
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(ct);
    }

    public Task<bool> ApiKeyExistsAsync(string apiKey, CancellationToken ct)
        => _db.ApiCredentials.AnyAsync(x => x.ApiKey == apiKey, ct);

    public Task<bool> ApiKeyExistsAsync(Guid excludingId, string apiKey, CancellationToken ct)
        => _db.ApiCredentials.AnyAsync(x => x.Id != excludingId && x.ApiKey == apiKey, ct);
}

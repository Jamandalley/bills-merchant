using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Application.Abstractions.Repositories;

public interface IApiCredentialRepository : IGenericRepository<ApiCredential>
{
    Task<List<ApiCredential>> GetFilteredAsync(ApiCredentialFilterRequest filter, CancellationToken ct);
    Task<bool> ApiKeyExistsAsync(string apiKey, CancellationToken ct);
    Task<bool> ApiKeyExistsAsync(Guid excludingId, string apiKey, CancellationToken ct);
}

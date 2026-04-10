using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Infrastructure.Mappings;

public static class ApiCredentialMapping
{
    public static ApiCredentialDto ToDto(this ApiCredential i) => new(
        i.Id,
        i.TenantId,
        i.Label,
        i.ApiKey,
        i.Environment,
        i.Scopes,
        i.IsActive,
        i.ExpiresAt,
        i.LastUsedAt);
}

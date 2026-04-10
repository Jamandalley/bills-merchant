using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Infrastructure.Mappings;

public static class BillerMapping
{
    public static BillerDto ToDto(this Biller i) => new(
        i.Id,
        i.TenantId,
        i.Name, 
        i.Category,
        i.ProviderCode,
        i.LogoUrl);
}
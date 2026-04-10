using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Infrastructure.Mappings;

public static class TenantMapping
{
    public static TenantDto ToDto(this Tenant i) => new(
        i.Id, 
        i.BusinessName, 
        i.Slug,
        i.Status,
        i.PlanId,
        i.ContactEmail,
        i.PhoneNumber,
        i.LogoUrl,
        i.WebhookUrl);
    
}
using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Infrastructure.Mappings;

public static class CustomerMapping
{
    public static CustomerDto ToDto(this Customer i) => new(
        i.Id,
        i.TenantId,
        i.FullName, 
        i.PhoneNumber,
        i.Email,
        i.ExternalRef);
    
}
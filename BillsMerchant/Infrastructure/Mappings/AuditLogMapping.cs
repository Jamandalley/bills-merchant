using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Infrastructure.Mappings;

public static class AuditLogMapping
{
    public static AuditLogDto ToDto(this AuditLog item) => new(
        item.Id,
        item.TenantId,
        item.UserId,
        item.Action,
        item.Resource,
        item.ResourceId,
        item.IpAddress,
        item.Payload,
        item.OccurredAt);
}

using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Infrastructure.Mappings;

public static class InvoiceMapping
{
    public static InvoiceDto ToDto(this Invoice i) => new(
        i.Id,
        i.TenantId,
        i.SubscriptionId,
        i.InvoiceRef,
        i.Amount,
        i.Status,
        i.DueDate,
        i.PaidAt);
}

using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Infrastructure.Mappings;

public static class WebhookDeliveryMapping
{
    public static WebhookDeliveryDto ToDto(this WebhookDelivery item) => new(
        item.Id,
        item.TenantId,
        item.BillPaymentId,
        item.EventType,
        item.Payload,
        item.StatusCode,
        item.Attempts,
        item.NextRetryAt,
        item.DeliveredAt,
        item.CreatedAt);
}

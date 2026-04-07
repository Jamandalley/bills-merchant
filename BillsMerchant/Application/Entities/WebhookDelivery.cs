using System.Text.Json;

namespace BillsMerchant.Application.Entities;

public class WebhookDelivery
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid? BillPaymentId { get; set; }
    public string EventType { get; set; } = default!;
    public JsonDocument Payload { get; set; } = default!;
    public int? StatusCode { get; set; }
    public int Attempts { get; set; }
    public DateTime? NextRetryAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Tenant Tenant { get; set; } = default!;
    public BillPayment? BillPayment { get; set; }
}
using System.Text.Json;

namespace BillsMerchant.Shared.Models;

public record CreateWebhookDeliveryRequest(
    Guid TenantId,
    Guid? BillPaymentId,
    string EventType,
    JsonDocument Payload,
    int? StatusCode,
    int Attempts,
    DateTime? NextRetryAt,
    DateTime? DeliveredAt,
    DateTime CreatedAt);

public record UpdateWebhookDeliveryRequest(
    Guid Id,
    Guid? TenantId,
    Guid? BillPaymentId,
    string? EventType,
    JsonDocument? Payload,
    int? StatusCode,
    int? Attempts,
    DateTime? NextRetryAt,
    DateTime? DeliveredAt,
    DateTime? CreatedAt);

public record WebhookDeliveryDto(
    Guid Id,
    Guid TenantId,
    Guid? BillPaymentId,
    string EventType,
    JsonDocument Payload,
    int? StatusCode,
    int Attempts,
    DateTime? NextRetryAt,
    DateTime? DeliveredAt,
    DateTime CreatedAt);

public record WebhookDeliveryFilterRequest(
    Guid? TenantId,
    Guid? BillPaymentId,
    string? EventType,
    int? StatusCode);

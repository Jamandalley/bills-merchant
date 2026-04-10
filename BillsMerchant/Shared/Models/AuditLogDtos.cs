using System.Text.Json;

namespace BillsMerchant.Shared.Models;

public record CreateAuditLogRequest(
    Guid TenantId,
    Guid? UserId,
    string Action,
    string Resource,
    string? ResourceId,
    string? IpAddress,
    JsonDocument? Payload,
    DateTime OccurredAt);

public record UpdateAuditLogRequest(
    Guid Id,
    Guid? TenantId,
    Guid? UserId,
    string? Action,
    string? Resource,
    string? ResourceId,
    string? IpAddress,
    JsonDocument? Payload,
    DateTime? OccurredAt);

public record AuditLogDto(
    Guid Id,
    Guid TenantId,
    Guid? UserId,
    string Action,
    string Resource,
    string? ResourceId,
    string? IpAddress,
    JsonDocument? Payload,
    DateTime OccurredAt);

public record AuditLogFilterRequest(
    Guid? TenantId,
    Guid? UserId,
    string? Action,
    string? Resource);

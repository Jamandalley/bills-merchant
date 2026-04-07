using System.Text.Json;
using BillsMerchant.Contracts.Enums;

namespace BillsMerchant.Application.Entities;

public class AuditLog
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid? UserId { get; set; }
    public string Action { get; set; } = default!;       // e.g. "credential.revoked"
    public string Resource { get; set; } = default!;     // e.g. "ApiCredential"
    public string? ResourceId { get; set; }
    public string? IpAddress { get; set; }
    public JsonDocument? Payload { get; set; }
    public DateTime OccurredAt { get; set; }

    // Navigation
    public Tenant Tenant { get; set; } = default!;
    public User? User { get; set; }
}
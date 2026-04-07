using BillsMerchant.Contracts.Enums;

namespace BillsMerchant.Application.Entities;

public class ApiCredential
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Label { get; set; } = default!;
    public string ApiKey { get; set; } = default!;       // public key prefix (e.g. pk_live_...)
    public string SecretHash { get; set; } = default!;   // hashed secret key
    public EnvType Environment { get; set; }
    public string[] Scopes { get; set; } = [];           // e.g. ["payments:write", "billers:read"]
    public bool IsActive { get; set; } = true;
    public DateTime? ExpiresAt { get; set; }
    public DateTime? LastUsedAt { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Tenant Tenant { get; set; } = default!;
}
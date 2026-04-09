using BillsMerchant.Contracts.Enums;

namespace BillsMerchant.Shared.Models;

public record CreateApiCredentialRequest(
    Guid TenantId,
    string Label,
    string ApiKey,
    string SecretHash,
    EnvType Environment,
    string[] Scopes,
    bool IsActive,
    DateTime? ExpiresAt,
    DateTime? LastUsedAt);

public record UpdateApiCredentialRequest(
    Guid Id,
    Guid? TenantId,
    string? Label,
    string? ApiKey,
    string? SecretHash,
    EnvType? Environment,
    string[]? Scopes,
    bool? IsActive,
    DateTime? ExpiresAt,
    DateTime? LastUsedAt);

public record ApiCredentialDto(
    Guid Id,
    Guid TenantId,
    string Label,
    string ApiKey,
    EnvType Environment,
    string[] Scopes,
    bool IsActive,
    DateTime? ExpiresAt,
    DateTime? LastUsedAt);

public record ApiCredentialFilterRequest(
    Guid? TenantId,
    string? Label,
    string? ApiKey,
    EnvType? Environment,
    bool? IsActive);

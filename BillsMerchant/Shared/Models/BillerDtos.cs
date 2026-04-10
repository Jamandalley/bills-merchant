using BillsMerchant.Contracts.Enums;

namespace BillsMerchant.Shared.Models;

public record CreateBillerRequest(
    Guid TenantId, 
    string Name, 
    BillerCategory Category, 
    string ProviderCode,
    string LogoUrl);
    
    public record UpdateBillerRequest(
        Guid Id,
        Guid? TenantId,
        string? Name,
        BillerCategory? Category,
        string? ProviderCode,
        string? LogoUrl
    );
    
    public record BillerDto(
        Guid Id,
        Guid TenantId,
        string Name,
        BillerCategory? Category,
        string? ProviderCode,
        string? LogoUrl
    );
    
    public record BillerFilterRequest(
        Guid? TenantId,
        string? Name,
        BillerCategory? Category,
        string? ProviderCode
    );
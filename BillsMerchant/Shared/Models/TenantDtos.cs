using BillsMerchant.Contracts.Enums;

namespace BillsMerchant.Shared.Models

{
    public record CreateTenantRequest(
        string BusinessName, 
        string Slug,
        TenantStatus Status,
        Guid PlanId,
        string ContactEmail,
        string PhoneNumber,
        string LogoUrl,
        string WebhookUrl
    );

    public record UpdateTenantRequest(
        Guid Id,
        string BusinessName,
        string Slug,
        TenantStatus? Status,
        Guid? PlanId,
        string? ContactEmail,
        string? PhoneNumber,
        string? LogoUrl,
        string? WebhookUrl
    );
    
    public record TenantDto(
        Guid Id,
        string BusinessName, 
        string Slug,
        TenantStatus? Status,
        Guid? PlanId,
        string? ContactEmail,
        string? PhoneNumber,
        string? LogoUrl,
        string? WebhookUrl
    );
    
    public record TenantFilterRequest(
        string? BusinessName, 
        string? Slug,
        TenantStatus? Status,
        Guid? PlanId,
        string? ContactEmail,
        string? PhoneNumber
    );
}
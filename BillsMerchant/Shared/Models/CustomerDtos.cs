namespace BillsMerchant.Shared.Models;

public record CreateCustomerRequest(
    Guid TenantId, 
    string FullName, 
    string PhoneNumber,
    string Email, 
    string ExternalRef);
    
public record UpdateCustomerRequest(
    Guid Id,
    Guid? TenantId,
    string? FullName,
    string? PhoneNumber,
    string? Email,
    string? ExternalRef
);
    
public record CustomerDto(
    Guid Id,
    Guid TenantId, 
    string FullName, 
    string? PhoneNumber,
    string? Email, 
    string? ExternalRef
);
    
public record CustomerFilterRequest(
    Guid? TenantId, 
    string? FullName, 
    string? PhoneNumber,
    string? Email
);
using BillsMerchant.Contracts.Enums;

namespace BillsMerchant.Shared.Models;

public record CreateUserRequest(
    Guid TenantId,
    string Email,
    string PasswordHash,
    UserRole Role,
    bool IsActive,
    bool TwoFactorEnabled,
    string? RefreshToken);

public record UpdateUserRequest(
    Guid Id,
    Guid? TenantId,
    string? Email,
    string? PasswordHash,
    UserRole? Role,
    bool? IsActive,
    bool? TwoFactorEnabled,
    string? RefreshToken,
    DateTime? LastLoginAt);

public record UserDto(
    Guid Id,
    Guid TenantId,
    string Email,
    UserRole Role,
    bool IsActive,
    bool TwoFactorEnabled,
    string? RefreshToken,
    DateTime? LastLoginAt);

public record UserFilterRequest(
    Guid? TenantId,
    string? Email,
    UserRole? Role,
    bool? IsActive,
    bool? TwoFactorEnabled);

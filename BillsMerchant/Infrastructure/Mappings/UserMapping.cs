using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Infrastructure.Mappings;

public static class UserMapping
{
    public static UserDto ToDto(this User i) => new(
        i.Id,
        i.TenantId,
        i.Email,
        i.Role,
        i.IsActive,
        i.TwoFactorEnabled,
        i.RefreshToken,
        i.LastLoginAt);
}

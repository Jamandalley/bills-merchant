using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Application.Abstractions.Services;

public interface IUserService
{
    Task<Response> CreateAsync(CreateUserRequest request, CancellationToken ct);
    Task<Response<List<UserDto>>> GetAllAsync(UserFilterRequest filter, CancellationToken ct);
    Task<Response<UserDto>> GetAsync(Guid id, CancellationToken ct);
    Task<Response> UpdateAsync(UpdateUserRequest request, CancellationToken ct);
}

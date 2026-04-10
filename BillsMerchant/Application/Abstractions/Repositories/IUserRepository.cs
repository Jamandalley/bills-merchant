using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Application.Abstractions.Repositories;

public interface IUserRepository : IGenericRepository<User>
{
    Task<List<User>> GetFilteredAsync(UserFilterRequest filter, CancellationToken ct);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct);
    Task<bool> EmailExistsAsync(Guid excludingId, string email, CancellationToken ct);
}

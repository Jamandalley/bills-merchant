using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Persistence.Factory;
using BillsMerchant.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace BillsMerchant.Infrastructure.Repositories;

public class UserRepository(MerchantsDbContext db) : GenericRepository<User>(db), IUserRepository
{
    private readonly MerchantsDbContext _db = db;

    public async Task<List<User>> GetFilteredAsync(UserFilterRequest filter, CancellationToken ct)
    {
        return await _db.Users
            .AsNoTracking()
            .Where(x =>
                (filter.TenantId == null || x.TenantId == filter.TenantId) &&
                (filter.Email == null || x.Email == filter.Email) &&
                (filter.Role == null || x.Role == filter.Role) &&
                (filter.IsActive == null || x.IsActive == filter.IsActive) &&
                (filter.TwoFactorEnabled == null || x.TwoFactorEnabled == filter.TwoFactorEnabled))
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(ct);
    }

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct)
        => _db.Users.AnyAsync(x => x.Email == email, ct);

    public Task<bool> EmailExistsAsync(Guid excludingId, string email, CancellationToken ct)
        => _db.Users.AnyAsync(x => x.Id != excludingId && x.Email == email, ct);
}

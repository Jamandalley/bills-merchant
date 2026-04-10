using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Persistence.Factory;
using BillsMerchant.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace BillsMerchant.Infrastructure.Repositories;

public class CustomerRepository(MerchantsDbContext db): GenericRepository<Customer>(db), ICustomerRepository
{
        private readonly MerchantsDbContext _db = db;
    
        public async Task<List<Customer>> GetFilteredAsync(CustomerFilterRequest filter, CancellationToken ct)
        {
            return await _db.Customers
                .AsNoTracking()
                .Where(lp =>
                    (filter.TenantId == null || lp.TenantId == filter.TenantId) &&
                    (filter.FullName == null || lp.FullName == filter.FullName) &&
                    (filter.PhoneNumber == null || lp.PhoneNumber == filter.PhoneNumber) &&
                    (filter.Email == null || lp.Email == filter.Email))
                .OrderBy(lp => lp.CreatedAt)
                .ToListAsync(ct);
        }

        public Task<bool> EmailExistsAsync(string email, CancellationToken ct)
            => _db.Customers.AnyAsync(x => x.Email == email, ct);

        public Task<bool> PhoneExistsAsync(string phoneNumber, CancellationToken ct)
            => _db.Customers.AnyAsync(x => x.PhoneNumber == phoneNumber, ct);
}

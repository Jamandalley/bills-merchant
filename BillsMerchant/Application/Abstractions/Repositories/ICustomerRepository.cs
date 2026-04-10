using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Application.Abstractions.Repositories;

public interface ICustomerRepository : IGenericRepository<Customer>
{
    Task<List<Customer>> GetFilteredAsync(CustomerFilterRequest filter, CancellationToken ct);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct);
    Task<bool> PhoneExistsAsync(string phoneNumber, CancellationToken ct);
}

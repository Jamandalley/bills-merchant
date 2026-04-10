using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Application.Abstractions.Services;

public interface ICustomerService
{
    Task<Response> CreateAsync(CreateCustomerRequest request, CancellationToken ct);
    Task<Response<List<CustomerDto>>> GetAllAsync(CustomerFilterRequest filter, CancellationToken ct);
    Task<Response<CustomerDto>> GetAsync(Guid id, CancellationToken ct);
    Task<Response> UpdateAsync(UpdateCustomerRequest request, CancellationToken ct);
}
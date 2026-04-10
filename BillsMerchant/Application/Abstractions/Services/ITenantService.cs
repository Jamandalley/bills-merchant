using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Application.Abstractions.Services;

public interface ITenantService
{
    Task<Response> CreateAsync(CreateTenantRequest request, CancellationToken ct);
    Task<Response<List<TenantDto>>> GetAllAsync(TenantFilterRequest filter, CancellationToken ct);
    Task<Response<TenantDto>> GetAsync(Guid id, CancellationToken ct);
    Task<Response> UpdateAsync(UpdateTenantRequest request, CancellationToken ct);
}
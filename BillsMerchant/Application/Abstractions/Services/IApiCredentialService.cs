using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Application.Abstractions.Services;

public interface IApiCredentialService
{
    Task<Response> CreateAsync(CreateApiCredentialRequest request, CancellationToken ct);
    Task<Response<List<ApiCredentialDto>>> GetAllAsync(ApiCredentialFilterRequest filter, CancellationToken ct);
    Task<Response<ApiCredentialDto>> GetAsync(Guid id, CancellationToken ct);
    Task<Response> UpdateAsync(UpdateApiCredentialRequest request, CancellationToken ct);
}

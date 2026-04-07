using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Application.Abstractions.Services;

public interface IBillerService
{
    Task<Response> CreateAsync(CreateBillerRequest request, CancellationToken ct);
    Task<Response<List<BillerDto>>> GetAllAsync(BillerFilterRequest filter, CancellationToken ct);
    Task<Response<BillerDto>> GetAsync(string id, CancellationToken ct);
    Task<Response> UpdateAsync(UpdateBillerRequest request, CancellationToken ct);
}
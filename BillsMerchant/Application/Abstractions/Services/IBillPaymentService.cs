using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Application.Abstractions.Services;

public interface IBillPaymentService
{
    Task<Response> CreateAsync(CreateBillPaymentRequest request, CancellationToken ct);
    Task<Response<List<BillPaymentDto>>> GetAllAsync(BillPaymentFilterRequest filter, CancellationToken ct);
    Task<Response<BillPaymentDto>> GetAsync(Guid id, CancellationToken ct);
    Task<Response> UpdateAsync(UpdateBillPaymentRequest request, CancellationToken ct);
}

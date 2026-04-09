using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Application.Abstractions.Services;

public interface IInvoiceService
{
    Task<Response> CreateAsync(CreateInvoiceRequest request, CancellationToken ct);
    Task<Response<List<InvoiceDto>>> GetAllAsync(InvoiceFilterRequest filter, CancellationToken ct);
    Task<Response<InvoiceDto>> GetAsync(Guid id, CancellationToken ct);
    Task<Response> UpdateAsync(UpdateInvoiceRequest request, CancellationToken ct);
}

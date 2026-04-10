using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Application.Abstractions.Repositories;

public interface IInvoiceRepository : IGenericRepository<Invoice>
{
    Task<List<Invoice>> GetFilteredAsync(InvoiceFilterRequest filter, CancellationToken ct);
    Task<bool> InvoiceRefExistsAsync(string invoiceRef, CancellationToken ct);
    Task<bool> InvoiceRefExistsAsync(Guid excludingId, string invoiceRef, CancellationToken ct);
}

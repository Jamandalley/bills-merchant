using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Persistence.Factory;
using BillsMerchant.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace BillsMerchant.Infrastructure.Repositories;

public class InvoiceRepository(MerchantsDbContext db) : GenericRepository<Invoice>(db), IInvoiceRepository
{
    private readonly MerchantsDbContext _db = db;

    public async Task<List<Invoice>> GetFilteredAsync(InvoiceFilterRequest filter, CancellationToken ct)
    {
        return await _db.Invoices
            .AsNoTracking()
            .Where(x =>
                (filter.TenantId == null || x.TenantId == filter.TenantId) &&
                (filter.SubscriptionId == null || x.SubscriptionId == filter.SubscriptionId) &&
                (filter.InvoiceRef == null || x.InvoiceRef == filter.InvoiceRef) &&
                (filter.Status == null || x.Status == filter.Status))
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(ct);
    }

    public Task<bool> InvoiceRefExistsAsync(string invoiceRef, CancellationToken ct)
        => _db.Invoices.AnyAsync(x => x.InvoiceRef == invoiceRef, ct);

    public Task<bool> InvoiceRefExistsAsync(Guid excludingId, string invoiceRef, CancellationToken ct)
        => _db.Invoices.AnyAsync(x => x.Id != excludingId && x.InvoiceRef == invoiceRef, ct);
}

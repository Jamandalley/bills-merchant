using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Api.Endpoints;

public static class InvoiceEndpoint
{
    public static void MapInvoiceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/invoices").WithTags("Invoices");

        group.MapPost("/", async (
            CreateInvoiceRequest request,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateAsync(request, ct);
            return result.Success ? Results.Ok(result) : Results.BadRequest(result);
        });

        group.MapGet("/", async ([AsParameters] InvoiceFilterRequest filter,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAllAsync(filter, ct);
            return Results.Ok(result);
        });

        group.MapGet("/{id}", async (
            Guid id,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAsync(id, ct);
            return result.Success ? Results.Ok(result) : Results.NotFound(result);
        });

        group.MapPut("/", async (
            UpdateInvoiceRequest request,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateAsync(request, ct);
            return result.Success ? Results.Ok(result) : Results.BadRequest(result);
        });
    }
}

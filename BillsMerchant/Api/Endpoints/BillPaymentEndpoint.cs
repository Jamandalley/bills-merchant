using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Api.Endpoints;

public static class BillPaymentEndpoint
{
    public static void MapBillPaymentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/bill-payments").WithTags("BillPayments");

        group.MapPost("/", async (
            CreateBillPaymentRequest request,
            IBillPaymentService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateAsync(request, ct);
            return result.Success ? Results.Ok(result) : Results.BadRequest(result);
        });

        group.MapGet("/", async ([AsParameters] BillPaymentFilterRequest filter,
            IBillPaymentService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAllAsync(filter, ct);
            return Results.Ok(result);
        });

        group.MapGet("/{id}", async (
            Guid id,
            IBillPaymentService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAsync(id, ct);
            return result.Success ? Results.Ok(result) : Results.NotFound(result);
        });

        group.MapPut("/", async (
            UpdateBillPaymentRequest request,
            IBillPaymentService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateAsync(request, ct);
            return result.Success ? Results.Ok(result) : Results.BadRequest(result);
        });
    }
}

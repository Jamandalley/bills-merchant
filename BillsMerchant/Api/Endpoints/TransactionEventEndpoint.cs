using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Api.Endpoints;

public static class TransactionEventEndpoint
{
    public static void MapTransactionEventEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/transaction-events").WithTags("TransactionEvents");

        group.MapPost("/", async (
            CreateTransactionEventRequest request,
            ITransactionEventService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateAsync(request, ct);
            return result.Success ? Results.Ok(result) : Results.BadRequest(result);
        });

        group.MapGet("/", async (
            [AsParameters] TransactionEventFilterRequest filter,
            ITransactionEventService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAllAsync(filter, ct);
            return Results.Ok(result);
        });

        group.MapGet("/{id}", async (
            Guid id,
            ITransactionEventService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAsync(id, ct);
            return result.Success ? Results.Ok(result) : Results.NotFound(result);
        });

        group.MapPut("/", async (
            UpdateTransactionEventRequest request,
            ITransactionEventService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateAsync(request, ct);
            return result.Success ? Results.Ok(result) : Results.BadRequest(result);
        });
    }
}

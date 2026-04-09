using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Api.Endpoints;

public static class SubscriptionEndpoint
{
    public static void MapSubscriptionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/subscriptions").WithTags("Subscriptions");

        group.MapPost("/", async (
            CreateSubscriptionRequest request,
            ISubscriptionService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateAsync(request, ct);
            return result.Success ? Results.Ok(result) : Results.BadRequest(result);
        });

        group.MapGet("/", async ([AsParameters] SubscriptionFilterRequest filter,
            ISubscriptionService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAllAsync(filter, ct);
            return Results.Ok(result);
        });

        group.MapGet("/{id}", async (
            Guid id,
            ISubscriptionService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAsync(id, ct);
            return result.Success ? Results.Ok(result) : Results.NotFound(result);
        });

        group.MapPut("/", async (
            UpdateSubscriptionRequest request,
            ISubscriptionService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateAsync(request, ct);
            return result.Success ? Results.Ok(result) : Results.BadRequest(result);
        });
    }
}

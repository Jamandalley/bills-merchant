using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Api.Endpoints;

public static class WebhookDeliveryEndpoint
{
    public static void MapWebhookDeliveryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/webhook-deliveries").WithTags("WebhookDeliveries");

        group.MapPost("/", async (
            CreateWebhookDeliveryRequest request,
            IWebhookDeliveryService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateAsync(request, ct);
            return result.Success ? Results.Ok(result) : Results.BadRequest(result);
        });

        group.MapGet("/", async (
            [AsParameters] WebhookDeliveryFilterRequest filter,
            IWebhookDeliveryService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAllAsync(filter, ct);
            return Results.Ok(result);
        });

        group.MapGet("/{id}", async (
            Guid id,
            IWebhookDeliveryService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAsync(id, ct);
            return result.Success ? Results.Ok(result) : Results.NotFound(result);
        });

        group.MapPut("/", async (
            UpdateWebhookDeliveryRequest request,
            IWebhookDeliveryService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateAsync(request, ct);
            return result.Success ? Results.Ok(result) : Results.BadRequest(result);
        });
    }
}

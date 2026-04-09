using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Api.Endpoints;

public static class UserEndpoint
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/users").WithTags("Users");

        group.MapPost("/", async (
            CreateUserRequest request,
            IUserService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateAsync(request, ct);
            return result.Success ? Results.Ok(result) : Results.BadRequest(result);
        });

        group.MapGet("/", async ([AsParameters] UserFilterRequest filter,
            IUserService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAllAsync(filter, ct);
            return Results.Ok(result);
        });

        group.MapGet("/{id}", async (
            Guid id,
            IUserService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAsync(id, ct);
            return result.Success ? Results.Ok(result) : Results.NotFound(result);
        });

        group.MapPut("/", async (
            UpdateUserRequest request,
            IUserService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateAsync(request, ct);
            return result.Success ? Results.Ok(result) : Results.BadRequest(result);
        });
    }
}

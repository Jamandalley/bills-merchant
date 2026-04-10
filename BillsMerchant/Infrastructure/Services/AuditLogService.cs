using BillsMerchant.Application.Abstractions;
using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Mappings;
using BillsMerchant.Shared.Enums;
using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Infrastructure.Services;

public class AuditLogService(
    IAuditLogRepository auditLogRepository,
    ITenantRepository tenantRepository,
    IUserRepository userRepository,
    IUnitOfWork uow) : IAuditLogService
{
    public async Task<Response> CreateAsync(CreateAuditLogRequest request, CancellationToken ct)
    {
        var errors = await ValidateAsync(request.TenantId, request.UserId, request.Action, request.Resource, ct);
        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        var item = new AuditLog
        {
            TenantId = request.TenantId,
            UserId = request.UserId,
            Action = request.Action.Trim(),
            Resource = request.Resource.Trim(),
            ResourceId = NormalizeOptional(request.ResourceId),
            IpAddress = NormalizeOptional(request.IpAddress),
            Payload = request.Payload,
            OccurredAt = request.OccurredAt
        };

        await uow.ExecuteAsync(async () => { await auditLogRepository.AddAsync(item, ct); }, ct);
        return Response.Ok();
    }

    public async Task<Response<List<AuditLogDto>>> GetAllAsync(AuditLogFilterRequest? filter, CancellationToken ct)
    {
        var items = filter is null
            ? (await auditLogRepository.GetAllAsync(ct)).ToList()
            : await auditLogRepository.GetFilteredAsync(filter, ct);
        return Response<List<AuditLogDto>>.Ok(items.Select(x => x.ToDto()).ToList());
    }

    public async Task<Response<AuditLogDto>> GetAsync(Guid id, CancellationToken ct)
    {
        var item = await auditLogRepository.GetAsync(id, ct);
        return item is null
            ? Response<AuditLogDto>.Fail(ResponseCode.NotFound, ["Audit log not found"])
            : Response<AuditLogDto>.Ok(item.ToDto());
    }

    public async Task<Response> UpdateAsync(UpdateAuditLogRequest request, CancellationToken ct)
    {
        var item = await auditLogRepository.GetAsync(request.Id, ct);
        if (item is null)
            return Response.Fail(ResponseCode.NotFound, ["Audit log not found"]);

        var tenantId = request.TenantId ?? item.TenantId;
        var userId = request.UserId ?? item.UserId;
        var action = request.Action ?? item.Action;
        var resource = request.Resource ?? item.Resource;

        var errors = await ValidateAsync(tenantId, userId, action, resource, ct);
        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        if (request.TenantId != null)
            item.TenantId = request.TenantId.Value;
        if (request.UserId != null || item.UserId != null)
            item.UserId = request.UserId;
        if (!string.IsNullOrWhiteSpace(request.Action))
            item.Action = request.Action.Trim();
        if (!string.IsNullOrWhiteSpace(request.Resource))
            item.Resource = request.Resource.Trim();
        if (request.ResourceId != null)
            item.ResourceId = NormalizeOptional(request.ResourceId);
        if (request.IpAddress != null)
            item.IpAddress = NormalizeOptional(request.IpAddress);
        if (request.Payload != null)
            item.Payload = request.Payload;
        if (request.OccurredAt != null)
            item.OccurredAt = request.OccurredAt.Value;

        await uow.ExecuteAsync(() =>
        {
            auditLogRepository.Update(item);
            return Task.CompletedTask;
        }, ct);

        return Response.Ok();
    }

    private async Task<List<string>> ValidateAsync(Guid tenantId, Guid? userId, string action, string resource, CancellationToken ct)
    {
        var errors = new List<string>();

        if (tenantId == Guid.Empty)
            errors.Add("TenantId is required.");
        else if (await tenantRepository.GetAsync(tenantId, ct) is null)
            errors.Add("Invalid tenant Id.");

        if (string.IsNullOrWhiteSpace(action))
            errors.Add("Action is required.");

        if (string.IsNullOrWhiteSpace(resource))
            errors.Add("Resource is required.");

        if (userId != null)
        {
            if (userId == Guid.Empty)
            {
                errors.Add("UserId is invalid.");
            }
            else
            {
                var user = await userRepository.GetAsync(userId.Value, ct);
                if (user is null)
                    errors.Add("Invalid user Id.");
                else if (user.TenantId != tenantId)
                    errors.Add("User does not belong to the tenant.");
            }
        }

        return errors;
    }

    private static string? NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

using BillsMerchant.Application.Abstractions;
using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Mappings;
using BillsMerchant.Shared.Enums;
using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Infrastructure.Services;

public class TenantService(
    ITenantRepository tenantRepository,
    IPlanRepository planRepository,
    IUnitOfWork uow) : ITenantService
{
    public async Task<Response> CreateAsync(CreateTenantRequest request, CancellationToken ct)
    {
        var errors = await ValidateAsync(
            request.BusinessName,
            request.Slug,
            request.PlanId,
            request.ContactEmail,
            ct);

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        var tenant = new Tenant
        {
            BusinessName = request.BusinessName.Trim(),
            Slug = request.Slug.Trim(),
            Status = request.Status,
            PlanId = request.PlanId,
            ContactEmail = request.ContactEmail.Trim(),
            PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim(),
            LogoUrl = string.IsNullOrWhiteSpace(request.LogoUrl) ? null : request.LogoUrl.Trim(),
            WebhookUrl = string.IsNullOrWhiteSpace(request.WebhookUrl) ? null : request.WebhookUrl.Trim()
        };

        await uow.ExecuteAsync(async () =>
        {
            await tenantRepository.AddAsync(tenant, ct);
        }, ct);

        return Response.Ok();
    }

    public async Task<Response<List<TenantDto>>> GetAllAsync(TenantFilterRequest? filter, CancellationToken ct)
    {
        var items = filter is null
            ? await tenantRepository.GetAllAsync(ct)
            : await tenantRepository.GetFilteredAsync(filter, ct);
        return Response<List<TenantDto>>.Ok(items.Select(i => i.ToDto()).ToList());
    }

    public async Task<Response<TenantDto>> GetAsync(Guid id, CancellationToken ct)
    {
        var item = await tenantRepository.GetAsync(id, ct);
        return item is null
            ? Response<TenantDto>.Fail(ResponseCode.NotFound, ["Tenant not found"])
            : Response<TenantDto>.Ok(item.ToDto());
    }

    public async Task<Response> UpdateAsync(UpdateTenantRequest request, CancellationToken ct)
    {
        var item = await tenantRepository.GetAsync(request.Id, ct);

        if (item is null)
            return Response.Fail(ResponseCode.NotFound, ["Tenant not found"]);

        var businessName = request.BusinessName ?? item.BusinessName;
        var slug = request.Slug ?? item.Slug;
        var planId = request.PlanId ?? item.PlanId;
        var contactEmail = request.ContactEmail ?? item.ContactEmail;

        var errors = await ValidateAsync(
            businessName,
            slug,
            planId,
            contactEmail,
            ct,
            request.Id);

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        if (!string.IsNullOrEmpty(request.BusinessName))
            item.BusinessName = request.BusinessName;
        if (!string.IsNullOrEmpty(request.Slug))
            item.Slug = request.Slug;
        if (request.Status != null)
            item.Status = request.Status.Value;
        if (request.PlanId != null)
            item.PlanId = request.PlanId.Value;
        if (!string.IsNullOrEmpty(request.ContactEmail))
            item.ContactEmail = request.ContactEmail;
        if (!string.IsNullOrEmpty(request.PhoneNumber))
            item.PhoneNumber = request.PhoneNumber;
        if (!string.IsNullOrEmpty(request.LogoUrl))
            item.LogoUrl = request.LogoUrl;
        if (!string.IsNullOrEmpty(request.WebhookUrl))
            item.WebhookUrl = request.WebhookUrl;

        await uow.ExecuteAsync(() =>
        {
            tenantRepository.Update(item);
            return Task.CompletedTask;
        }, ct);

        return Response.Ok();
    }

    private async Task<List<string>> ValidateAsync(
        string businessName,
        string slug,
        Guid planId,
        string contactEmail,
        CancellationToken ct,
        Guid? excludeId = null)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(businessName))
            errors.Add("BusinessName is required.");
        if (string.IsNullOrWhiteSpace(slug))
            errors.Add("Slug is required.");
        if (planId == Guid.Empty)
            errors.Add("PlanId is required.");
        if (string.IsNullOrWhiteSpace(contactEmail))
            errors.Add("ContactEmail is required.");
        else if (!System.Net.Mail.MailAddress.TryCreate(contactEmail, out _))
            errors.Add("ContactEmail is not valid.");

        if (planId != Guid.Empty)
        {
            if (await planRepository.GetAsync(planId, ct) is null)
                errors.Add("Invalid plan Id.");
        }

        return errors;
    }
}

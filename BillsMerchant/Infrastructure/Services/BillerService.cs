using BillsMerchant.Application.Abstractions;
using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Mappings;
using BillsMerchant.Infrastructure.Repositories;
using BillsMerchant.Shared.Enums;
using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Infrastructure.Services;

public class BillerService(
    IBillerRepository billerRepository,
    ITenantRepository tenantRepository,
    IUnitOfWork uow):IBillerService
{
    public async Task<Response> CreateAsync(CreateBillerRequest request, CancellationToken ct)
    {
        var errors = await ValidateAsync(
            request.TenantId,
            request.Name,
            request.ProviderCode,
            request.Category,
            ct);

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        var biller = new Biller
        {
            TenantId = request.TenantId,
            Name = request.Name.Trim(),
            Category = request.Category,
            ProviderCode = request.ProviderCode.Trim(),
            LogoUrl = string.IsNullOrWhiteSpace(request.LogoUrl) ? null : request.LogoUrl.Trim(),
        };

        await uow.ExecuteAsync(async () =>
        {
            await billerRepository.AddAsync(biller, ct);
        }, ct);

        return Response.Ok();
    }

    public async Task<Response<List<BillerDto>>> GetAllAsync(BillerFilterRequest? filter, CancellationToken ct)
    {
        var items = filter is null
            ? await billerRepository.GetAllAsync(ct)
            : await billerRepository.GetFilteredAsync(filter, ct);
        return Response<List<BillerDto>>.Ok(items.Select(i => i.ToDto()).ToList());
    }

    public async Task<Response<BillerDto>> GetAsync(Guid id, CancellationToken ct)
    {
        var item = await billerRepository.GetAsync(id, ct);
        return item is null
            ? Response<BillerDto>.Fail(ResponseCode.NotFound, ["Biller not found"])
            : Response<BillerDto>.Ok(item.ToDto());
    }

    public async Task<Response> UpdateAsync(UpdateBillerRequest request, CancellationToken ct)
    {
        var item = await billerRepository.GetAsync(request.Id, ct);

        if (item is null)
            return Response.Fail(ResponseCode.NotFound, ["Biller not found"]);

        var tenantId = request.TenantId ?? item.TenantId;
        var name = request.Name ?? item.Name;
        var providerCode = request.ProviderCode ?? item.ProviderCode;
        var category = request.Category ?? item.Category;

        var errors = await ValidateAsync(
            tenantId,
            name,
            providerCode,
            category,
            ct);

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        if (request.TenantId != null)
            item.TenantId = request.TenantId.Value;
        if (!string.IsNullOrEmpty(request.Name))
            item.Name = request.Name;
        if (request.Category != null)
            item.Category = request.Category.Value;
        if (!string.IsNullOrEmpty(request.ProviderCode))
            item.ProviderCode = request.ProviderCode;
        if (!string.IsNullOrEmpty(request.LogoUrl))
            item.LogoUrl = request.LogoUrl;

        await uow.ExecuteAsync(() =>
        {
            billerRepository.Update(item);
            return Task.CompletedTask;
        }, ct);

        return Response.Ok();
    }

    private async Task<List<string>> ValidateAsync(
        Guid tenantId,
        string name,
        string providerCode,
        BillsMerchant.Contracts.Enums.BillerCategory category,
        CancellationToken ct)
    {
        var errors = new List<string>();

        if (tenantId == Guid.Empty)
            errors.Add("TenantId is required.");
        if (string.IsNullOrWhiteSpace(name))
            errors.Add("Name is required.");
        if (string.IsNullOrWhiteSpace(providerCode))
            errors.Add("ProviderCode is required.");
        if (!Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.BillerCategory), category))
            errors.Add("Category is invalid.");

        if (tenantId != Guid.Empty)
        {
            if (await tenantRepository.GetAsync(tenantId, ct) is null)
                errors.Add("Invalid tenant Id.");
        }

        return errors;
    }
}

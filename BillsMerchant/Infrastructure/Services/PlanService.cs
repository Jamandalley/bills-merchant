using BillsMerchant.Application.Abstractions;
using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Mappings;
using BillsMerchant.Shared.Enums;
using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Infrastructure.Services;

public class PlanService(IPlanRepository planRepository, IUnitOfWork uow) : IPlanService
{
    public async Task<Response> CreateAsync(CreatePlanRequest request, CancellationToken ct)
    {
        var errors = await ValidateAsync(
            request.Name,
            request.Features,
            request.MonthlyFee,
            request.TransactionLimit,
            request.ApiCallLimit,
            ct);

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        var name = request.Name.Trim();

        if (await planRepository.NameExistsAsync(name, ct))
            return Response.Fail(ResponseCode.Conflict, ["Plan name already exists."]);

        var plan = new Plan
        {
            Name = name,
            ApiCallLimit = request.ApiCallLimit,
            Features = request.Features.Trim(),
            MonthlyFee = request.MonthlyFee,
            TransactionLimit = request.TransactionLimit
        };

        await uow.ExecuteAsync(async () =>
        {
            await planRepository.AddAsync(plan, ct);
        }, ct);

        return Response.Ok();
    }

    public async Task<Response<List<PlanDto>>> GetAllAsync(PlanFilterRequest? filter, CancellationToken ct)
    {
        var items = filter is null
            ? await planRepository.GetAllAsync(ct)
            : await planRepository.GetFilteredAsync(filter, ct);
        return Response<List<PlanDto>>.Ok(items.Select(i => i.ToDto()).ToList());
    }

    public async Task<Response<PlanDto>> GetAsync(Guid id, CancellationToken ct)
    {
        var item = await planRepository.GetAsync(id, ct);
        return item is null
            ? Response<PlanDto>.Fail(ResponseCode.NotFound, ["Plan not found"])
            : Response<PlanDto>.Ok(item.ToDto());
    }

    public async Task<Response> UpdateAsync(UpdatePlanRequest request, CancellationToken ct)
    {
        var item = await planRepository.GetAsync(request.Id, ct);

        if (item is null)
            return Response.Fail(ResponseCode.NotFound, ["Plan not found"]);

        var name = request.Name ?? item.Name;
        var features = request.Features ?? item.Features;
        var monthlyFee = request.MonthlyFee ?? item.MonthlyFee;
        var transactionLimit = request.TransactionLimit ?? item.TransactionLimit;
        var apiCallLimit = request.ApiCallLimit ?? item.ApiCallLimit;

        var errors = await ValidateAsync(name, features, monthlyFee, transactionLimit, apiCallLimit, ct);

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        if (!string.IsNullOrEmpty(request.Name))
            item.Name = request.Name;
        if (request.MonthlyFee != null)
            item.MonthlyFee = request.MonthlyFee.Value;
        if (request.TransactionLimit != null)
            item.TransactionLimit = request.TransactionLimit.Value;
        if (request.ApiCallLimit != null)
            item.ApiCallLimit = request.ApiCallLimit.Value;
        if (!string.IsNullOrEmpty(request.Features))
            item.Features = request.Features;

        await uow.ExecuteAsync(() =>
        {
            planRepository.Update(item);
            return Task.CompletedTask;
        }, ct);

        return Response.Ok();
    }

    private async Task<List<string>> ValidateAsync(
        string name,
        string features,
        decimal monthlyFee,
        int transactionLimit,
        int apiCallLimit,
        CancellationToken ct)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(name))
            errors.Add("Name is required.");
        if (string.IsNullOrWhiteSpace(features))
            errors.Add("Features is required.");
        if (monthlyFee < 0)
            errors.Add("MonthlyFee cannot be negative.");
        if (transactionLimit < 0)
            errors.Add("TransactionLimit cannot be negative.");
        if (apiCallLimit < 0)
            errors.Add("ApiCallLimit cannot be negative.");

        return errors;
    }
}

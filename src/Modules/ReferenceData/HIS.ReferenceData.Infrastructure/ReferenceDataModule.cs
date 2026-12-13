using HIS.Contracts.Querying;
using HIS.Contracts;
using HIS.Infrastructure.Common.Modules;
using HIS.Infrastructure.Common.Web;
using HIS.ReferenceData.Application.Abstractions;
using HIS.ReferenceData.Application.AppLookups.Commands;
using HIS.ReferenceData.Application.AppLookups.Queries;
using HIS.ReferenceData.Application.Mappings;
using HIS.ReferenceData.Contracts.AppLookups;
using HIS.ReferenceData.Contracts;
using HIS.ReferenceData.Infrastructure.Persistence.Repositories;
using HIS.ReferenceData.Infrastructure.Persistence;
using HIS.Security.Contracts;
using MediatR;

namespace HIS.ReferenceData.Infrastructure;

public static class ReferenceDataModule
{
    public static IServiceCollection AddReferenceDataModule(this IServiceCollection services)
    {
        services.AddModuleApplication(typeof(AppLookupProfile).Assembly);
        services.AddModuleModel<ReferenceDataModelConfiguration>();
        services.AddModuleSeeder<ReferenceDataSeeder>();

        services.AddScoped<IAppLookupDetailRepository, AppLookupDetailRepository>();
        services.AddScoped<IAppLookupMasterRepository, AppLookupMasterRepository>();
        services.AddScoped<ILookupReferenceService, LookupReferenceService>();

        return services;
    }

    public static IEndpointRouteBuilder MapReferenceDataEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/AppLookup")
            .WithTags("AppLookup");

        group.MapPost("/query", Query)
            .RequireAuthorization(Permissions.LookupsView)
            .WithName("QueryAppLookups")
            .Produces<ApiResponse<PagedResult<AppLookupMasterDto>>>(StatusCodes.Status200OK)
            .Produces<ApiResponse<PagedResult<AppLookupMasterDto>>>(StatusCodes.Status500InternalServerError);

        group.MapGet("/{lookupCode}", GetByCode)
            .RequireAuthorization(Permissions.LookupsView)
            .WithName("GetAppLookupByCode")
            .Produces<ApiResponse<AppLookupMasterDto>>(StatusCodes.Status200OK)
            .Produces<ApiResponse<AppLookupMasterDto>>(StatusCodes.Status404NotFound);

        group.MapGet("/{masterId:guid}/details", GetDetails)
            .RequireAuthorization(Permissions.LookupsView)
            .WithName("GetAppLookupDetails")
            .Produces<ApiResponse<IEnumerable<AppLookupDetailDto>>>(StatusCodes.Status200OK);

        group.MapPost("/masters", CreateMaster)
            .ValidateBody<CreateAppLookupMasterDto>()
            .RequireAuthorization(Permissions.LookupsManage)
            .WithName("CreateAppLookupMaster")
            .Produces<ApiResponse<AppLookupMasterDto>>(StatusCodes.Status201Created)
            .Produces<ApiResponse<AppLookupMasterDto>>(StatusCodes.Status400BadRequest);

        group.MapPost("/details", CreateDetail)
            .ValidateBody<CreateAppLookupDetailDto>()
            .RequireAuthorization(Permissions.LookupsManage)
            .WithName("CreateAppLookupDetail")
            .Produces<ApiResponse<AppLookupDetailDto>>(StatusCodes.Status201Created)
            .Produces<ApiResponse<AppLookupDetailDto>>(StatusCodes.Status400BadRequest);

        return endpoints;
    }

    private static async Task<IResult> Query(
        QueryRequest request,
        IMediator mediator,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        try
        {
            var data = await mediator.Send(new GetLookupDataQuery(request), cancellationToken);
            return Ok(data, "Lookup data retrieved successfully", context);
        }
        catch (Exception exception)
        {
            return Error<PagedResult<AppLookupMasterDto>>(
                $"Error retrieving lookup data: {exception.Message}",
                StatusCodes.Status500InternalServerError,
                context);
        }
    }

    private static async Task<IResult> GetByCode(
        string lookupCode,
        bool? includeDetails,
        IMediator mediator,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        var data = await mediator.Send(
            new GetLookupMasterByCodeQuery(lookupCode, includeDetails ?? true),
            cancellationToken);

        return data is null
            ? Error<AppLookupMasterDto>("Lookup not found", StatusCodes.Status404NotFound, context)
            : Ok(data, "Lookup retrieved successfully", context);
    }

    private static async Task<IResult> GetDetails(
        Guid masterId,
        IMediator mediator,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        var data = await mediator.Send(
            new GetLookupDetailsByMasterIdQuery(masterId),
            cancellationToken);
        return Ok(data, "Lookup details retrieved successfully", context);
    }

    private static async Task<IResult> CreateMaster(
        CreateAppLookupMasterDto request,
        IMediator mediator,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        try
        {
            var data = await mediator.Send(new CreateAppLookupMasterCommand(request), cancellationToken);
            var response = Success(data, "Lookup master created successfully", context, StatusCodes.Status201Created);
            return Results.Created($"/api/AppLookup/{Uri.EscapeDataString(data.LookupCode)}", response);
        }
        catch (InvalidOperationException exception)
        {
            return Error<AppLookupMasterDto>(exception.Message, StatusCodes.Status400BadRequest, context);
        }
    }

    private static async Task<IResult> CreateDetail(
        CreateAppLookupDetailDto request,
        IMediator mediator,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        try
        {
            var data = await mediator.Send(new CreateAppLookupDetailCommand(request), cancellationToken);
            var response = Success(data, "Lookup detail created successfully", context, StatusCodes.Status201Created);
            return Results.Created($"/api/AppLookup/{data.LookupMasterID}/details", response);
        }
        catch (InvalidOperationException exception)
        {
            return Error<AppLookupDetailDto>(exception.Message, StatusCodes.Status400BadRequest, context);
        }
    }

    private static IResult Ok<T>(T data, string message, HttpContext context) =>
        Results.Ok(Success(data, message, context, StatusCodes.Status200OK));

    private static ApiResponse<T> Success<T>(
        T data,
        string message,
        HttpContext context,
        int statusCode) =>
        ApiResponse<T>.Ok(data, message, statusCode) with
        {
            TraceId = context.TraceIdentifier
        };

    private static IResult Error<T>(string message, int statusCode, HttpContext context)
    {
        var response = ApiResponse<T>.Fail(message, statusCode: statusCode) with
        {
            TraceId = context.TraceIdentifier
        };
        return Results.Json(response, statusCode: statusCode);
    }
}

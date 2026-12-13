using HIS.Contracts.Querying;
using HIS.Contracts;
using HIS.Identity.Application.Abstractions;
using HIS.Identity.Application.Mappings;
using HIS.Identity.Application.SystemUsers.Commands;
using HIS.Identity.Application.SystemUsers.Queries;
using HIS.Identity.Contracts.SystemUsers;
using HIS.Identity.Contracts;
using HIS.Identity.Infrastructure.Persistence.Repositories;
using HIS.Identity.Infrastructure.Persistence;
using HIS.Identity.Infrastructure.Services;
using HIS.Infrastructure.Common.Modules;
using HIS.Infrastructure.Common.Web;
using MediatR;

namespace HIS.Identity.Infrastructure;

public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services)
    {
        services.AddModuleApplication(typeof(SystemUserProfile).Assembly);
        services.AddModuleModel<IdentityModelConfiguration>();
        services.AddModuleControllers(typeof(IdentityModule).Assembly);

        services.AddScoped<ISystemUserRepository, SystemUserRepository>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IIdentityReferenceService, IdentityReferenceService>();

        return services;
    }

    public static IEndpointRouteBuilder MapIdentityEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/SystemUser").WithTags("SystemUser").RequireAuthorization();
        group.MapPost("/query", Query);
        group.MapGet("", GetAll);
        group.MapGet("/{id:guid}", Get);
        group.MapPost("", Create).ValidateBody<CreateSystemUserDto>();
        group.MapPut("/{id:guid}", Update).ValidateBody<UpdateSystemUserDto>();
        group.MapDelete("/{id:guid}", Delete);
        return endpoints;
    }

    private static async Task<IResult> Query(QueryRequest request, IMediator mediator, HttpContext http, CancellationToken ct)
    {
        try { return Ok(await mediator.Send(new GetSystemUserDataQuery(request), ct), "System user data retrieved successfully", http); }
        catch (Exception ex) { return Error<PagedResult<SystemUserDto>>($"Error retrieving system user data: {ex.Message}", 500, http); }
    }

    private static async Task<IResult> GetAll(bool? includeInactive, int? roleId, int? page, int? pageSize, IMediator mediator, HttpContext http, CancellationToken ct) =>
        Ok(await mediator.Send(new GetSystemUserListQuery(includeInactive ?? false, roleId), ct), "System users retrieved successfully", http);

    private static async Task<IResult> Get(Guid id, IMediator mediator, HttpContext http, CancellationToken ct)
    {
        var user = await mediator.Send(new GetSystemUserByIdQuery(id), ct);
        return user is null ? Error<SystemUserDto>("User not found", 404, http) : Ok(user, "User retrieved successfully", http);
    }

    private static async Task<IResult> Create(CreateSystemUserDto request, IMediator mediator, HttpContext http, CancellationToken ct)
    {
        try
        {
            var user = await mediator.Send(new CreateSystemUserCommand(request), ct);
            return Results.Created($"/api/SystemUser/{user.Oid}", Success(user, "System user created successfully", 201, http));
        }
        catch (InvalidOperationException ex) { return Error<SystemUserDto>(ex.Message, 400, http); }
    }

    private static async Task<IResult> Update(Guid id, UpdateSystemUserDto request, IMediator mediator, HttpContext http, CancellationToken ct)
    {
        if (id != request.Oid) return Error<SystemUserDto>("User ID mismatch", 400, http);
        try { return Ok(await mediator.Send(new UpdateSystemUserCommand(request), ct), "User updated successfully", http); }
        catch (KeyNotFoundException) { return Error<SystemUserDto>("User not found", 404, http); }
        catch (InvalidOperationException ex) { return Error<SystemUserDto>(ex.Message, 400, http); }
    }

    private static async Task<IResult> Delete(Guid id, IMediator mediator, HttpContext http, CancellationToken ct)
    {
        try
        {
            return await mediator.Send(new DeleteSystemUserCommand(id), ct)
                ? Ok<object?>(null, "System user deleted successfully", http)
                : Error<object?>("User not found", 404, http);
        }
        catch (Exception ex) { return Error<object?>($"Error deleting user: {ex.Message}", 500, http); }
    }

    private static IResult Ok<T>(T data, string message, HttpContext http) => Results.Ok(Success(data, message, 200, http));
    private static ApiResponse<T> Success<T>(T data, string message, int status, HttpContext http) => ApiResponse<T>.Ok(data, message, status) with { TraceId = http.TraceIdentifier };
    private static IResult Error<T>(string message, int status, HttpContext http) => Results.Json(ApiResponse<T>.Fail(message, statusCode: status) with { TraceId = http.TraceIdentifier }, statusCode: status);
}

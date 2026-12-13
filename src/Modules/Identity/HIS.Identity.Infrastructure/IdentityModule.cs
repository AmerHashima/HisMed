using HIS.Contracts.Querying;
using HIS.Contracts;
using HIS.Identity.Application;
using HIS.Identity.Application.Abstractions;
using HIS.Identity.Application.Mappings;
using HIS.Identity.Application.SystemUsers.Commands;
using HIS.Identity.Application.SystemUsers.Queries;
using HIS.Identity.Contracts.Auth;
using HIS.Identity.Contracts.SystemUsers;
using HIS.Identity.Contracts;
using HIS.Identity.Infrastructure.Persistence.Repositories;
using HIS.Identity.Infrastructure.Persistence;
using HIS.Identity.Infrastructure.Services;
using HIS.Infrastructure.Common.Modules;
using HIS.Infrastructure.Common.Web;
using HIS.Security.Contracts;
using HIS.SharedKernel;
using MediatR;

namespace HIS.Identity.Infrastructure;

public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddModuleApplication(typeof(SystemUserProfile).Assembly);
        services.AddModuleModel<IdentityModelConfiguration>();
        services.AddModuleDbContext<IdentityDbContext>(configuration, IdentityDbContext.Schema);
        services.AddModuleControllers(typeof(IdentityModule).Assembly);

        services.AddScoped<ISystemUserRepository, SystemUserRepository>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IIdentityReferenceService, IdentityReferenceService>();
        services.AddScoped<SessionService>();
        services.AddScoped<ISessionService>(provider => provider.GetRequiredService<SessionService>());
        services.AddScoped<ISessionValidator>(provider => provider.GetRequiredService<SessionService>());
        services.AddScoped<IUserAccountGuard, UserAccountGuard>();

        return services;
    }

    public static IEndpointRouteBuilder MapIdentityEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/SystemUser").WithTags("SystemUser");
        group.MapPost("/query", Query).RequireAuthorization(Permissions.UsersView);
        group.MapGet("", GetAll).RequireAuthorization(Permissions.UsersView);
        group.MapGet("/{id:guid}", Get).RequireAuthorization(Permissions.UsersView);
        group.MapPost("", Create).ValidateBody<CreateSystemUserDto>().RequireAuthorization(Permissions.UsersCreate);
        group.MapPut("/{id:guid}", Update).ValidateBody<UpdateSystemUserDto>().RequireAuthorization(Permissions.UsersUpdate);
        group.MapDelete("/{id:guid}", Delete).RequireAuthorization(Permissions.UsersDelete);
        group.MapPost("/{id:guid}/reset-password", ResetPassword)
            .ValidateBody<ResetPasswordDto>()
            .RequireAuthorization(Permissions.UsersResetPassword);
        group.MapPost("/{id:guid}/sessions/revoke", SignOut).RequireAuthorization(Permissions.UsersManageSessions);
        return endpoints;
    }

    private static async Task<IResult> Query(QueryRequest request, IMediator mediator, HttpContext http, CancellationToken ct)
    {
        return Ok(await mediator.Send(new GetSystemUserDataQuery(request), ct), "System user data retrieved successfully", http);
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

    private static async Task<IResult> Delete(Guid id, IMediator mediator, HttpContext http, CancellationToken ct) =>
        await mediator.Send(new DeleteSystemUserCommand(id), ct)
            ? Ok<object?>(null, "System user deleted successfully", http)
            : Error<object?>("User not found", 404, http);

    private static async Task<IResult> ResetPassword(
        Guid id, ResetPasswordDto request, IMediator mediator, HttpContext http, CancellationToken ct)
    {
        await mediator.Send(new ResetPasswordCommand(id, request), ct);
        return Ok<object?>(null, LocalizedText.Pick("Password changed", "تم تغيير كلمة المرور"), http);
    }

    private static async Task<IResult> SignOut(Guid id, IMediator mediator, HttpContext http, CancellationToken ct)
    {
        await mediator.Send(new SignOutUserCommand(id), ct);
        return Ok<object?>(null, LocalizedText.Pick("The user was signed out", "تم إنهاء جلسات المستخدم"), http);
    }

    private static IResult Ok<T>(T data, string message, HttpContext http) => Results.Ok(Success(data, message, 200, http));
    private static ApiResponse<T> Success<T>(T data, string message, int status, HttpContext http) => ApiResponse<T>.Ok(data, message, status) with { TraceId = http.TraceIdentifier };
    private static IResult Error<T>(string message, int status, HttpContext http) => Results.Json(ApiResponse<T>.Fail(message, statusCode: status) with { TraceId = http.TraceIdentifier }, statusCode: status);
}

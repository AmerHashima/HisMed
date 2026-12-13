using HIS.Contracts.Querying;
using HIS.Contracts;
using HIS.Infrastructure.Common.Web;
using HIS.Security.Application.Roles.Commands;
using HIS.Security.Application.Roles.Queries;
using HIS.Security.Contracts;
using HIS.Security.Contracts.Roles;
using MediatR;

namespace HIS.Security.Infrastructure;

internal static class RoleEndpointMappings
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/Role")
            .WithTags("Role");

        group.MapPost("/query", Query).RequireAuthorization(Permissions.RolesView);
        group.MapGet("", GetAll).RequireAuthorization(Permissions.RolesView);
        group.MapGet("/{id:guid}", GetById).RequireAuthorization(Permissions.RolesView);
        group.MapPost("", Create).ValidateBody<CreateRoleDto>().RequireAuthorization(Permissions.RolesCreate);
        group.MapPut("/{id:guid}", Update).ValidateBody<UpdateRoleDto>().RequireAuthorization(Permissions.RolesUpdate);
        group.MapDelete("/{id:guid}", Delete).RequireAuthorization(Permissions.RolesDelete);
    }

    private static async Task<IResult> Query(
        QueryRequest request,
        IMediator mediator,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        try
        {
            var data = await mediator.Send(new GetRoleDataQuery(request), cancellationToken);
            return Ok(data, "Role data retrieved successfully", context);
        }
        catch (Exception exception)
        {
            return Error<PagedResult<RoleDto>>(
                $"Error retrieving role data: {exception.Message}",
                StatusCodes.Status500InternalServerError,
                context);
        }
    }

    private static async Task<IResult> GetAll(
        IMediator mediator,
        HttpContext context,
        CancellationToken cancellationToken) =>
        Ok(
            await mediator.Send(new GetRoleListQuery(), cancellationToken),
            "Roles retrieved successfully",
            context);

    private static async Task<IResult> GetById(
        Guid id,
        IMediator mediator,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        var role = await mediator.Send(new GetRoleByIdQuery(id), cancellationToken);
        return role is null
            ? Error<RoleDto>("Role not found", StatusCodes.Status404NotFound, context)
            : Ok(role, "Role retrieved successfully", context);
    }

    private static async Task<IResult> Create(
        CreateRoleDto request,
        IMediator mediator,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        try
        {
            var role = await mediator.Send(new CreateRoleCommand(request), cancellationToken);
            var response = Success(role, "Role created successfully", context, StatusCodes.Status201Created);
            return Results.Created($"/api/Role/{role.Oid}", response);
        }
        catch (InvalidOperationException exception)
        {
            return Error<RoleDto>(exception.Message, StatusCodes.Status400BadRequest, context);
        }
    }

    private static async Task<IResult> Update(
        Guid id,
        UpdateRoleDto request,
        IMediator mediator,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        if (id != request.Oid)
            return Error<RoleDto>("Role ID mismatch", StatusCodes.Status400BadRequest, context);

        try
        {
            var role = await mediator.Send(new UpdateRoleCommand(request), cancellationToken);
            return Ok(role, "Role updated successfully", context);
        }
        catch (KeyNotFoundException)
        {
            return Error<RoleDto>("Role not found", StatusCodes.Status404NotFound, context);
        }
        catch (InvalidOperationException exception)
        {
            return Error<RoleDto>(exception.Message, StatusCodes.Status400BadRequest, context);
        }
    }

    private static async Task<IResult> Delete(
        Guid id,
        IMediator mediator,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        try
        {
            var deleted = await mediator.Send(new DeleteRoleCommand(id), cancellationToken);
            return deleted
                ? Ok<object?>(null, "Role deleted successfully", context)
                : Error<object?>("Role not found", StatusCodes.Status404NotFound, context);
        }
        catch (InvalidOperationException exception)
        {
            return Error<object?>(exception.Message, StatusCodes.Status400BadRequest, context);
        }
        catch (Exception exception)
        {
            return Error<object?>(
                $"Error deleting role: {exception.Message}",
                StatusCodes.Status500InternalServerError,
                context);
        }
    }

    private static IResult Ok<T>(T data, string message, HttpContext context) =>
        Results.Ok(Success(data, message, context, StatusCodes.Status200OK));

    private static ApiResponse<T> Success<T>(
        T data,
        string message,
        HttpContext context,
        int statusCode) =>
        ApiResponse<T>.Ok(data, message, statusCode) with { TraceId = context.TraceIdentifier };

    private static IResult Error<T>(string message, int statusCode, HttpContext context) =>
        Results.Json(
            ApiResponse<T>.Fail(message, statusCode: statusCode) with { TraceId = context.TraceIdentifier },
            statusCode: statusCode);
}

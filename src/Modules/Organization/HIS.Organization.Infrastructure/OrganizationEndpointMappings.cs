using System.Security.Claims;
using HIS.Contracts;
using HIS.Infrastructure.Common;
using HIS.Infrastructure.Common.Web;
using HIS.Organization.Application.Departments.Commands;
using HIS.Organization.Application.Departments.Queries;
using HIS.Organization.Application.Facilities.Commands;
using HIS.Organization.Application.Facilities.Queries;
using HIS.Organization.Application.HospitalBranches.Commands;
using HIS.Organization.Application.HospitalBranches.Queries;
using HIS.Organization.Application.UserBranches.Commands;
using HIS.Organization.Application.UserBranches.Queries;
using HIS.Organization.Contracts.Departments;
using HIS.Organization.Contracts.Facilities;
using HIS.Organization.Contracts.HospitalBranches;
using HIS.Organization.Contracts.UserBranches;
using HIS.Security.Contracts;
using MediatR;

namespace HIS.Organization.Infrastructure;

internal static class OrganizationEndpointMappings
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        var facilities = endpoints.MapGroup("/api/v1/facilities").WithTags("Organization");
        facilities.MapGet("", async ([AsParameters] PageRequest page, bool? includeInactive, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.Ok(await sender.Send(new GetFacilitiesQuery(page, includeInactive ?? false), ct)))
            .RequireAuthorization(Permissions.FacilitiesView);
        facilities.MapPost("", async (SaveFacilityRequest request, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.From(await sender.Send(new SaveFacilityCommand(null, request), ct)))
            .ValidateBody<SaveFacilityRequest>().RequireAuthorization(Permissions.FacilitiesManage);
        facilities.MapPut("/{id:guid}", async (Guid id, SaveFacilityRequest request, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.From(await sender.Send(new SaveFacilityCommand(id, request), ct)))
            .ValidateBody<SaveFacilityRequest>().RequireAuthorization(Permissions.FacilitiesManage);

        var departments = endpoints.MapGroup("/api/v1/departments").WithTags("Organization");
        departments.MapGet("", async ([AsParameters] PageRequest page, bool? includeInactive, Guid? branchId, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.Ok(await sender.Send(new GetDepartmentsQuery(page, includeInactive ?? false, branchId), ct)))
            .RequireAuthorization(Permissions.DepartmentsView);
        departments.MapPost("", async (SaveDepartmentRequest request, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.From(await sender.Send(new SaveDepartmentCommand(null, request), ct)))
            .ValidateBody<SaveDepartmentRequest>().RequireAuthorization(Permissions.DepartmentsManage);
        departments.MapPut("/{id:guid}", async (Guid id, SaveDepartmentRequest request, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.From(await sender.Send(new SaveDepartmentCommand(id, request), ct)))
            .ValidateBody<SaveDepartmentRequest>().RequireAuthorization(Permissions.DepartmentsManage);

        var settings = endpoints.MapGroup("/api/v1/branches/{branchId:guid}/settings").WithTags("Organization");
        settings.MapGet("", async (Guid branchId, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.From(await sender.Send(new GetBranchSettingsQuery(branchId), ct)))
            .RequireAuthorization(Permissions.BranchesView);
        settings.MapPut("", async (Guid branchId, SaveBranchSettingsRequest request, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.From(await sender.Send(new SaveBranchSettingsCommand(branchId, request), ct)))
            .ValidateBody<SaveBranchSettingsRequest>().RequireAuthorization(Permissions.BranchesManage);

        endpoints.MapGet("/api/v1/me/branches", async (ClaimsPrincipal user, ISender sender, CancellationToken ct) =>
                user.GetUserId() is { } userId
                    ? ApiHttpResponses.From(await sender.Send(new GetUserBranchesQuery(userId), ct))
                    : Results.Unauthorized())
            .WithTags("Organization")
            .RequireAuthorization();

        var userBranches = endpoints.MapGroup("/api/v1/users/{userId:guid}/branches").WithTags("Organization");
        userBranches.MapGet("", async (Guid userId, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.From(await sender.Send(new GetUserBranchesQuery(userId), ct)))
            .RequireAuthorization(Permissions.UserBranchesManage);
        userBranches.MapPut("", async (Guid userId, ReplaceUserBranchesRequest request, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.From(await sender.Send(new ReplaceUserBranchesCommand(userId, request), ct)))
            .ValidateBody<ReplaceUserBranchesRequest>().RequireAuthorization(Permissions.UserBranchesManage);
    }
}

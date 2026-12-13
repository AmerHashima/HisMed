using HIS.Application.Common.Querying;
using HIS.Contracts.Querying;
using HIS.Organization.Application.Abstractions;
using HIS.Organization.Application.Departments.Queries;
using HIS.Organization.Contracts;
using HIS.Organization.Contracts.Departments;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Organization.Application.Departments.Handlers;

internal sealed class GetDepartmentsHandler(IOrganizationDbContext db, IBranchAccessService access)
    : IRequestHandler<GetDepartmentsQuery, PagedResult<DepartmentDto>>
{
    public async Task<PagedResult<DepartmentDto>> Handle(GetDepartmentsQuery query, CancellationToken cancellationToken)
    {
        var scope = await access.GetCurrentScopeAsync(cancellationToken);
        var search = query.Page.Search?.Trim();
        return await db.Departments.AsNoTracking()
            .Where(item => scope.All || scope.BranchIds.Contains(item.BranchId))
            .Where(item => query.BranchId == null || item.BranchId == query.BranchId)
            .Where(item => query.IncludeInactive || item.IsActive)
            .Where(item => string.IsNullOrEmpty(search) ||
                item.Code.Contains(search) || item.NameEn.Contains(search) || item.NameAr.Contains(search))
            .OrderBy(item => item.BranchId).ThenBy(item => item.Code)
            .Select(item => new DepartmentDto(
                item.Id, item.BranchId, item.ParentDepartmentId, item.Code, item.NameEn, item.NameAr,
                item.Kind.ToString(), item.IsActive))
            .ToPagedResultAsync(query.Page, cancellationToken);
    }
}

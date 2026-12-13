using HIS.Contracts;
using HIS.Contracts.Querying;
using HIS.Organization.Contracts.Departments;
using MediatR;

namespace HIS.Organization.Application.Departments.Queries;

public sealed record GetDepartmentsQuery(PageRequest Page, bool IncludeInactive, Guid? BranchId)
    : IRequest<PagedResult<DepartmentDto>>;

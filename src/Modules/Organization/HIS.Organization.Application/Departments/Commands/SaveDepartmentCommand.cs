using HIS.Application.Common;
using HIS.Organization.Contracts.Departments;

namespace HIS.Organization.Application.Departments.Commands;

/// <param name="Id">Null to add a new department.</param>
public sealed record SaveDepartmentCommand(Guid? Id, SaveDepartmentRequest Request) : ICommand<DepartmentDto>;

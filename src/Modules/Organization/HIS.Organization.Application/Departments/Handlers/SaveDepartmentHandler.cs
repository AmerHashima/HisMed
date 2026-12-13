using HIS.Organization.Application.Abstractions;
using HIS.Organization.Application.Departments.Commands;
using HIS.Organization.Contracts;
using HIS.Organization.Contracts.Departments;
using HIS.Organization.Domain;
using HIS.SharedKernel;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Organization.Application.Departments.Handlers;

internal sealed class SaveDepartmentHandler(
    IOrganizationDbContext db,
    IBranchReferenceService branches,
    IBranchAccessService access) : IRequestHandler<SaveDepartmentCommand, Result<DepartmentDto>>
{
    public async Task<Result<DepartmentDto>> Handle(SaveDepartmentCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var code = request.Code.Trim().ToUpperInvariant();

        if (!await branches.ExistsAsync(request.BranchId, cancellationToken))
            return Result<DepartmentDto>.Failure(OrganizationErrors.BranchNotFound);
        if (!(await access.GetCurrentScopeAsync(cancellationToken)).Includes(request.BranchId))
            return Result<DepartmentDto>.Failure(OrganizationErrors.BranchOutsideScope);

        var department = command.Id is { } id
            ? await db.Departments.SingleOrDefaultAsync(item => item.Id == id, cancellationToken)
            : new Department { BranchId = request.BranchId };
        if (department is null)
            return Result<DepartmentDto>.Failure(OrganizationErrors.DepartmentNotFound);
        if (department.BranchId != request.BranchId)
            return Result<DepartmentDto>.Failure(OrganizationErrors.DepartmentBranchIsFixed);
        if (await db.Departments.AnyAsync(
            item => item.BranchId == request.BranchId && item.Code == code && item.Id != department.Id, cancellationToken))
            return Result<DepartmentDto>.Failure(OrganizationErrors.CodeInUse);

        if (request.ParentDepartmentId is { } parentId)
        {
            var parents = await db.Departments.AsNoTracking()
                .Where(item => item.BranchId == request.BranchId)
                .ToDictionaryAsync(item => item.Id, item => item.ParentDepartmentId, cancellationToken);
            if (!parents.ContainsKey(parentId) || Department.WouldLoop(department.Id, parentId, parents))
                return Result<DepartmentDto>.Failure(OrganizationErrors.InvalidParent);
        }

        department.ParentDepartmentId = request.ParentDepartmentId;
        department.Code = code;
        department.NameEn = request.NameEn.Trim();
        department.NameAr = request.NameAr.Trim();
        department.Kind = Enum.Parse<DepartmentKind>(request.Kind, ignoreCase: true);
        department.IsActive = request.IsActive;
        if (command.Id is null)
            db.Departments.Add(department);
        await db.SaveChangesAsync(cancellationToken);

        return Result<DepartmentDto>.Success(new(
            department.Id, department.BranchId, department.ParentDepartmentId, department.Code, department.NameEn,
            department.NameAr, department.Kind.ToString(), department.IsActive));
    }
}

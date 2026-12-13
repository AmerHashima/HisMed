namespace HIS.Organization.Contracts.Departments;

/// <param name="Kind">Outpatient, Inpatient, Emergency, Operating, Laboratory, Radiology, Pharmacy or Administrative.</param>
public sealed record DepartmentDto(
    Guid Id, Guid BranchId, Guid? ParentDepartmentId, string Code, string NameEn, string NameAr, string Kind, bool IsActive);

/// <summary>The branch is fixed once the department is created.</summary>
public sealed record SaveDepartmentRequest(
    Guid BranchId, Guid? ParentDepartmentId, string Code, string NameEn, string NameAr, string Kind, bool IsActive = true);

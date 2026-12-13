using HIS.SharedKernel;

namespace HIS.Organization.Domain;

public enum DepartmentKind
{
    Outpatient = 1,
    Inpatient = 2,
    Emergency = 3,
    Operating = 4,
    Laboratory = 5,
    Radiology = 6,
    Pharmacy = 7,
    Administrative = 8
}

/// <summary>A unit inside one branch. Units can be nested, for example a ward under internal medicine.</summary>
public sealed class Department : AuditableEntity
{
    public Guid BranchId { get; set; }
    public Guid? ParentDepartmentId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public DepartmentKind Kind { get; set; }
    public bool IsActive { get; set; } = true;

    /// <summary>True when putting <paramref name="departmentId"/> under <paramref name="parentId"/> would close a loop.</summary>
    /// <param name="parents">Parent of every department of the branch.</param>
    public static bool WouldLoop(Guid departmentId, Guid? parentId, IReadOnlyDictionary<Guid, Guid?> parents)
    {
        var visited = new HashSet<Guid>();
        for (var current = parentId; current is { } id && visited.Add(id); current = parents.GetValueOrDefault(id))
        {
            if (id == departmentId)
                return true;
        }

        return false;
    }
}

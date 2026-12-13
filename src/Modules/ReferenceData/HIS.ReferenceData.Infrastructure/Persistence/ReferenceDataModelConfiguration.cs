using HIS.Infrastructure.Common.Persistence;
using HIS.ReferenceData.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.ReferenceData.Infrastructure.Persistence;

internal sealed class ReferenceDataModelConfiguration : IModuleModelConfiguration
{
    public void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppLookupMaster>().HasData(
            new AppLookupMaster
            {
                Oid = Guid.Parse("10000000-0000-0000-0000-000000000010"),
                LookupCode = "Days",
                LookupNameAr = "الايام",
                LookupNameEn = "Days",
                Description = "Days Of The Week",
                CreatedAt = new DateTime(2026, 3, 3)
            },
            new AppLookupMaster
            {
                Oid = Guid.Parse("10000000-0000-0000-0000-000000000011"),
                LookupCode = "Status",
                LookupNameAr = "الحاله",
                LookupNameEn = "Status",
                Description = "Doctor Status",
                CreatedAt = new DateTime(2026, 3, 15)
            });

        modelBuilder.Entity<AppLookupDetail>().HasData(
            Value("10000000-0000-0000-0010-000000000001", "10000000-0000-0000-0000-000000000010", "Sat", "السبت", "Saturday", 1, new DateTime(2026, 3, 3)),
            Value("10000000-0000-0000-0010-000000000002", "10000000-0000-0000-0000-000000000010", "Sun", "الاحد", "Sunday", 2, new DateTime(2026, 3, 3)),
            Value("10000000-0000-0000-0010-000000000003", "10000000-0000-0000-0000-000000000010", "Mon", "الاثنين", "Monday", 3, new DateTime(2026, 3, 3)),
            Value("10000000-0000-0000-0010-000000000004", "10000000-0000-0000-0000-000000000010", "Tue", "الثلاثاء", "Tuesday", 4, new DateTime(2026, 3, 3)),
            Value("10000000-0000-0000-0010-000000000005", "10000000-0000-0000-0000-000000000010", "Wed", "الاربعاء", "Wednesday", 5, new DateTime(2026, 3, 3)),
            Value("10000000-0000-0000-0010-000000000006", "10000000-0000-0000-0000-000000000010", "Thu", "الخميس", "Thursday", 6, new DateTime(2026, 3, 3)),
            Value("10000000-0000-0000-0011-000000000001", "10000000-0000-0000-0000-000000000011", "Avl", "متاح", "Available", 1, new DateTime(2026, 3, 15)),
            Value("10000000-0000-0000-0011-000000000002", "10000000-0000-0000-0000-000000000011", "NotAvl", "غير متاح", "Not Available", 2, new DateTime(2026, 3, 15)));
    }

    private static AppLookupDetail Value(string id, string masterId, string code, string nameAr, string nameEn, int sortOrder, DateTime createdAt) => new()
    {
        Oid = Guid.Parse(id),
        MasterID = Guid.Parse(masterId),
        ValueCode = code,
        ValueNameAr = nameAr,
        ValueNameEn = nameEn,
        SortOrder = sortOrder,
        IsDefault = false,
        IsActive = true,
        CreatedAt = createdAt
    };
}

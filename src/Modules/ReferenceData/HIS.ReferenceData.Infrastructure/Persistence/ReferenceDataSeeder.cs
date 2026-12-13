using HIS.Infrastructure.Common.Persistence;
using HIS.ReferenceData.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.ReferenceData.Infrastructure.Persistence;

internal sealed class ReferenceDataSeeder(HISDbContext context) : IModuleDataSeeder
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        // Migrations already seed Days/Status via HasData, so check for this seeder's own data instead of Any()
        if (await context.Set<AppLookupMaster>().AnyAsync(master => master.LookupCode == "IDENTITY_TYPE", cancellationToken))
            return;

        var lookupMasters = new List<AppLookupMaster>();
        var lookupDetails = new List<AppLookupDetail>();

        // Identity type
        var identityTypeMaster = new AppLookupMaster
        {
            Oid = Guid.Parse("10000000-0000-0000-0000-000000000001"),
            LookupCode = "IDENTITY_TYPE",
            LookupNameAr = "نوع الهوية",
            LookupNameEn = "Identity Type",
            Description = "Patient and User Identity Types",
            CreatedAt = DateTime.UtcNow
        };
        lookupMasters.Add(identityTypeMaster);

        lookupDetails.AddRange(new[]
        {
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0001-000000000001"),
                MasterID = identityTypeMaster.Oid,
                ValueCode = "NATIONAL_ID",
                ValueNameAr = "الهوية الوطنية",
                ValueNameEn = "National ID",
                SortOrder = 1,
                IsDefault = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0001-000000000002"),
                MasterID = identityTypeMaster.Oid,
                ValueCode = "PASSPORT",
                ValueNameAr = "جواز السفر",
                ValueNameEn = "Passport",
                SortOrder = 2,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0001-000000000003"),
                MasterID = identityTypeMaster.Oid,
                ValueCode = "IQAMA",
                ValueNameAr = "الإقامة",
                ValueNameEn = "Iqama (Residency)",
                SortOrder = 3,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        });

        // Gender
        var genderMaster = new AppLookupMaster
        {
            Oid = Guid.Parse("10000000-0000-0000-0000-000000000002"),
            LookupCode = "GENDER",
            LookupNameAr = "الجنس",
            LookupNameEn = "Gender",
            Description = "Patient and User Gender",
            CreatedAt = DateTime.UtcNow
        };
        lookupMasters.Add(genderMaster);

        lookupDetails.AddRange(new[]
        {
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0002-000000000001"),
                MasterID = genderMaster.Oid,
                ValueCode = "MALE",
                ValueNameAr = "ذكر",
                ValueNameEn = "Male",
                SortOrder = 1,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0002-000000000002"),
                MasterID = genderMaster.Oid,
                ValueCode = "FEMALE",
                ValueNameAr = "أنثى",
                ValueNameEn = "Female",
                SortOrder = 2,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        });

        // Marital status
        var maritalStatusMaster = new AppLookupMaster
        {
            Oid = Guid.Parse("10000000-0000-0000-0000-000000000003"),
            LookupCode = "MARITAL_STATUS",
            LookupNameAr = "الحالة الاجتماعية",
            LookupNameEn = "Marital Status",
            Description = "Patient Marital Status",
            CreatedAt = DateTime.UtcNow
        };
        lookupMasters.Add(maritalStatusMaster);

        lookupDetails.AddRange(new[]
        {
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0003-000000000001"),
                MasterID = maritalStatusMaster.Oid,
                ValueCode = "SINGLE",
                ValueNameAr = "أعزب",
                ValueNameEn = "Single",
                SortOrder = 1,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0003-000000000002"),
                MasterID = maritalStatusMaster.Oid,
                ValueCode = "MARRIED",
                ValueNameAr = "متزوج",
                ValueNameEn = "Married",
                SortOrder = 2,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0003-000000000003"),
                MasterID = maritalStatusMaster.Oid,
                ValueCode = "DIVORCED",
                ValueNameAr = "مطلق",
                ValueNameEn = "Divorced",
                SortOrder = 3,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0003-000000000004"),
                MasterID = maritalStatusMaster.Oid,
                ValueCode = "WIDOWED",
                ValueNameAr = "أرمل",
                ValueNameEn = "Widowed",
                SortOrder = 4,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        });

        // Nationality
        var nationalityMaster = new AppLookupMaster
        {
            Oid = Guid.Parse("10000000-0000-0000-0000-000000000004"),
            LookupCode = "NATIONALITY",
            LookupNameAr = "الجنسية",
            LookupNameEn = "Nationality",
            Description = "Patient Nationality",
            CreatedAt = DateTime.UtcNow
        };
        lookupMasters.Add(nationalityMaster);

        lookupDetails.AddRange(new[]
        {
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0004-000000000001"),
                MasterID = nationalityMaster.Oid,
                ValueCode = "SA",
                ValueNameAr = "سعودي",
                ValueNameEn = "Saudi",
                SortOrder = 1,
                IsDefault = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0004-000000000002"),
                MasterID = nationalityMaster.Oid,
                ValueCode = "EG",
                ValueNameAr = "مصري",
                ValueNameEn = "Egyptian",
                SortOrder = 2,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0004-000000000003"),
                MasterID = nationalityMaster.Oid,
                ValueCode = "JO",
                ValueNameAr = "أردني",
                ValueNameEn = "Jordanian",
                SortOrder = 3,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0004-000000000004"),
                MasterID = nationalityMaster.Oid,
                ValueCode = "YE",
                ValueNameAr = "يمني",
                ValueNameEn = "Yemeni",
                SortOrder = 4,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0004-000000000005"),
                MasterID = nationalityMaster.Oid,
                ValueCode = "SY",
                ValueNameAr = "سوري",
                ValueNameEn = "Syrian",
                SortOrder = 5,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0004-000000000006"),
                MasterID = nationalityMaster.Oid,
                ValueCode = "OTHER",
                ValueNameAr = "أخرى",
                ValueNameEn = "Other",
                SortOrder = 99,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        });

            

        // Department
        var departmentMaster = new AppLookupMaster
        {
            Oid = Guid.Parse("10000000-0000-0000-0000-000000000006"),
            LookupCode = "DEPARTMENT",
            LookupNameEn = "Department",
            LookupNameAr = "القسم",
            Description = "Hospital Departments",
            CreatedAt = DateTime.UtcNow
        };
        lookupMasters.Add(departmentMaster);

        lookupDetails.AddRange(new[]
        {
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0006-000000000001"),
                MasterID = departmentMaster.Oid,
                ValueCode = "EMERGENCY",
                ValueNameAr = "الطوارئ",
                ValueNameEn = "Emergency",
                SortOrder = 1,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0006-000000000002"),
                MasterID = departmentMaster.Oid,
                ValueCode = "ICU",
                ValueNameAr = "العناية المركزة",
                ValueNameEn = "Intensive Care Unit",
                SortOrder = 2,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0006-000000000003"),
                MasterID = departmentMaster.Oid,
                ValueCode = "SURGERY",
                ValueNameAr = "الجراحة",
                ValueNameEn = "Surgery",
                SortOrder = 3,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0006-000000000004"),
                MasterID = departmentMaster.Oid,
                ValueCode = "PEDIATRICS",
                ValueNameAr = "طب الأطفال",
                ValueNameEn = "Pediatrics",
                SortOrder = 4,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0006-000000000005"),
                MasterID = departmentMaster.Oid,
                ValueCode = "OB_GYN",
                ValueNameAr = "النساء والتوليد",
                ValueNameEn = "Obstetrics & Gynecology",
                SortOrder = 5,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0006-000000000006"),
                MasterID = departmentMaster.Oid,
                ValueCode = "CARDIOLOGY",
                ValueNameAr = "أمراض القلب",
                ValueNameEn = "Cardiology",
                SortOrder = 6,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0006-000000000007"),
                MasterID = departmentMaster.Oid,
                ValueCode = "ORTHOPEDICS",
                ValueNameAr = "جراحة العظام",
                ValueNameEn = "Orthopedics",
                SortOrder = 7,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0006-000000000008"),
                MasterID = departmentMaster.Oid,
                ValueCode = "RADIOLOGY",
                ValueNameAr = "الأشعة",
                ValueNameEn = "Radiology",
                SortOrder = 8,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0006-000000000009"),
                MasterID = departmentMaster.Oid,
                ValueCode = "LABORATORY",
                ValueNameAr = "المختبر",
                ValueNameEn = "Laboratory",
                SortOrder = 9,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0006-000000000010"),
                MasterID = departmentMaster.Oid,
                ValueCode = "PHARMACY",
                ValueNameAr = "الصيدلية",
                ValueNameEn = "Pharmacy",
                SortOrder = 10,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        });

        // Appointment status
        var appointmentStatusMaster = new AppLookupMaster
        {
            Oid = Guid.Parse("10000000-0000-0000-0000-000000000007"),
            LookupCode = "APPOINTMENT_STATUS",
            LookupNameAr = "حالة الموعد",
            LookupNameEn = "Appointment Status",
            Description = "Appointment Status Types",
            CreatedAt = DateTime.UtcNow
        };
        lookupMasters.Add(appointmentStatusMaster);

        lookupDetails.AddRange(new[]
        {
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0007-000000000001"),
                MasterID = appointmentStatusMaster.Oid,
                ValueCode = "SCHEDULED",
                ValueNameAr = "مجدول",
                ValueNameEn = "Scheduled",
                SortOrder = 1,
                IsDefault = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0007-000000000002"),
                MasterID = appointmentStatusMaster.Oid,
                ValueCode = "CONFIRMED",
                ValueNameAr = "مؤكد",
                ValueNameEn = "Confirmed",
                SortOrder = 2,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0007-000000000003"),
                MasterID = appointmentStatusMaster.Oid,
                ValueCode = "IN_PROGRESS",
                ValueNameAr = "قيد التنفيذ",
                ValueNameEn = "In Progress",
                SortOrder = 3,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0007-000000000004"),
                MasterID = appointmentStatusMaster.Oid,
                ValueCode = "COMPLETED",
                ValueNameAr = "مكتمل",
                ValueNameEn = "Completed",
                SortOrder = 4,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0007-000000000005"),
                MasterID = appointmentStatusMaster.Oid,
                ValueCode = "CANCELLED",
                ValueNameAr = "ملغي",
                ValueNameEn = "Cancelled",
                SortOrder = 5,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0007-000000000006"),
                MasterID = appointmentStatusMaster.Oid,
                ValueCode = "NO_SHOW",
                ValueNameAr = "لم يحضر",
                ValueNameEn = "No Show",
                SortOrder = 6,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        });

        // Encounter type
        var encounterTypeMaster = new AppLookupMaster
        {
            Oid = Guid.Parse("10000000-0000-0000-0000-000000000008"),
            LookupCode = "ENCOUNTER_TYPE",
            LookupNameAr = "نوع اللقاء",
            LookupNameEn = "Encounter Type",
            Description = "Encounter Types",
            CreatedAt = DateTime.UtcNow
        };
        lookupMasters.Add(encounterTypeMaster);

        lookupDetails.AddRange(new[]
        {
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0008-000000000001"),
                MasterID = encounterTypeMaster.Oid,
                ValueCode = "OUTPATIENT",
                ValueNameAr = "عيادات خارجية",
                ValueNameEn = "Outpatient",
                SortOrder = 1,
                IsDefault = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0008-000000000002"),
                MasterID = encounterTypeMaster.Oid,
                ValueCode = "INPATIENT",
                ValueNameAr = "مرضى داخليين",
                ValueNameEn = "Inpatient",
                SortOrder = 2,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0008-000000000003"),
                MasterID = encounterTypeMaster.Oid,
                ValueCode = "EMERGENCY",
                ValueNameAr = "طوارئ",
                ValueNameEn = "Emergency",
                SortOrder = 3,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new AppLookupDetail
            {
                Oid = Guid.Parse("10000000-0000-0000-0008-000000000004"),
                MasterID = encounterTypeMaster.Oid,
                ValueCode = "FOLLOW_UP",
                ValueNameAr = "متابعة",
                ValueNameEn = "Follow-up",
                SortOrder = 4,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        });

        context.AddRange(lookupMasters);
        context.AddRange(lookupDetails);
        await context.SaveChangesAsync(cancellationToken);
    }
}

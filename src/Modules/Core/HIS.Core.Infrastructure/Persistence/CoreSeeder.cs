using HIS.Core.Contracts;
using HIS.Core.Domain;
using HIS.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HIS.Core.Infrastructure.Persistence;

/// <summary>
/// First values for the two launch markets. Each list is filled only while it is empty, so nothing an
/// administrator changed is ever overwritten. Tax rates need the hospital's accountant to confirm them.
/// </summary>
internal sealed class CoreSeeder(CoreDbContext db) : IModuleDataSeeder
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (!await db.Currencies.AnyAsync(cancellationToken))
        {
            db.Currencies.AddRange(
                new Currency("EGP", "Egyptian Pound", "جنيه مصري", "ج.م", 2),
                new Currency("SAR", "Saudi Riyal", "ريال سعودي", "ر.س", 2));
        }

        if (!await db.Countries.AnyAsync(cancellationToken))
        {
            var egypt = new Country("EG", "Egypt", "مصر");
            var saudiArabia = new Country("SA", "Saudi Arabia", "السعودية");
            db.Countries.AddRange(egypt, saudiArabia);

            db.TaxCodes.AddRange(
                new TaxCode(egypt.Id, "EXEMPT", "VAT exempt", "معفى من الضريبة", TaxTreatment.Exempt, 0, null),
                new TaxCode(egypt.Id, "VAT14", "VAT 14%", "ضريبة القيمة المضافة 14%", TaxTreatment.Standard, 14, null),
                new TaxCode(saudiArabia.Id, "VAT15", "VAT 15%", "ضريبة القيمة المضافة 15%", TaxTreatment.Standard, 15, null),
                new TaxCode(saudiArabia.Id, "ZERO-HEALTH", "Zero rated: private healthcare to citizens",
                    "صفرية: رعاية صحية خاصة للمواطنين", TaxTreatment.ZeroRated, 0, "VATEX-SA-HEA"));
        }

        if (!await db.NumberSequences.AnyAsync(cancellationToken))
            db.NumberSequences.Add(new NumberSequence(DocumentTypes.PatientFile, null, "MRN", 1, 7));

        await db.SaveChangesAsync(cancellationToken);
    }
}

using HIS.Core.Contracts;
using HIS.Organization.Application.Abstractions;
using HIS.Organization.Application.Facilities.Commands;
using HIS.Organization.Contracts.Facilities;
using HIS.Organization.Domain;
using HIS.SharedKernel;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Organization.Application.Facilities.Handlers;

internal sealed class SaveFacilityHandler(IOrganizationDbContext db, ICoreReferenceService core)
    : IRequestHandler<SaveFacilityCommand, Result<FacilityDto>>
{
    public async Task<Result<FacilityDto>> Handle(SaveFacilityCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var code = request.Code.Trim().ToUpperInvariant();
        var country = request.CountryCode.Trim().ToUpperInvariant();
        var currency = request.CurrencyCode.Trim().ToUpperInvariant();

        var facility = command.Id is { } id
            ? await db.Facilities.SingleOrDefaultAsync(item => item.Id == id, cancellationToken)
            : new Facility();
        if (facility is null)
            return Result<FacilityDto>.Failure(OrganizationErrors.FacilityNotFound);
        if (await db.Facilities.AnyAsync(item => item.Code == code && item.Id != facility.Id, cancellationToken))
            return Result<FacilityDto>.Failure(OrganizationErrors.CodeInUse);
        if (!await core.CountryExistsAsync(country, cancellationToken))
            return Result<FacilityDto>.Failure(OrganizationErrors.UnknownCountry);
        if (!await core.CurrencyExistsAsync(currency, cancellationToken))
            return Result<FacilityDto>.Failure(OrganizationErrors.UnknownCurrency);
        if (!request.IsActive && await db.BranchSettings.AnyAsync(item => item.FacilityId == facility.Id, cancellationToken))
            return Result<FacilityDto>.Failure(OrganizationErrors.FacilityInUse);

        facility.Code = code;
        facility.NameEn = request.NameEn.Trim();
        facility.NameAr = request.NameAr.Trim();
        facility.CommercialRegistrationNumber = request.CommercialRegistrationNumber;
        facility.TaxNumber = request.TaxNumber;
        facility.HealthLicenseNumber = request.HealthLicenseNumber;
        facility.CountryCode = country;
        facility.CurrencyCode = currency;
        facility.TimeZoneId = request.TimeZoneId;
        facility.IsActive = request.IsActive;
        if (command.Id is null)
            db.Facilities.Add(facility);
        await db.SaveChangesAsync(cancellationToken);

        return Result<FacilityDto>.Success(new(
            facility.Id, facility.Code, facility.NameEn, facility.NameAr, facility.CommercialRegistrationNumber,
            facility.TaxNumber, facility.HealthLicenseNumber, facility.CountryCode, facility.CurrencyCode,
            facility.TimeZoneId, facility.IsActive));
    }
}

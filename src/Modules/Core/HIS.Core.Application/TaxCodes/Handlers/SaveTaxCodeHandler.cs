using HIS.Core.Application.TaxCodes.Commands;
using HIS.Core.Contracts;
using HIS.Core.Domain;
using HIS.SharedKernel;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Core.Application.TaxCodes.Handlers;

internal sealed class SaveTaxCodeHandler(ICoreDbContext db) : IRequestHandler<SaveTaxCodeCommand, Result<TaxCodeDto>>
{
    public async Task<Result<TaxCodeDto>> Handle(SaveTaxCodeCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var code = request.Code.Trim().ToUpperInvariant();
        var treatment = Enum.Parse<TaxTreatment>(request.Treatment, ignoreCase: true);
        if (!await db.Countries.AnyAsync(item => item.Id == request.CountryId, cancellationToken))
            return Result<TaxCodeDto>.Failure(CoreErrors.CountryNotFound);
        if (await db.TaxCodes.AnyAsync(item => item.Code == code && item.CountryId == request.CountryId && item.Id != command.Id, cancellationToken))
            return Result<TaxCodeDto>.Failure(CoreErrors.CodeInUse);

        TaxCode? entity;
        if (command.Id is { } id)
        {
            entity = await db.TaxCodes.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
            if (entity is null)
                return Result<TaxCodeDto>.Failure(CoreErrors.NotFound);
            entity.Update(
                request.CountryId, request.Code, request.NameEn, request.NameAr,
                treatment, request.Percentage, request.ExemptionReasonCode, request.IsActive);
        }
        else
        {
            entity = new TaxCode(
                request.CountryId, request.Code, request.NameEn, request.NameAr,
                treatment, request.Percentage, request.ExemptionReasonCode, request.IsActive);
            db.TaxCodes.Add(entity);
        }

        await db.SaveChangesAsync(cancellationToken);
        return Result<TaxCodeDto>.Success(new(
            entity.Id, entity.CountryId, entity.Code, entity.NameEn, entity.NameAr,
            entity.Treatment.ToString(), entity.Percentage, entity.ExemptionReasonCode, entity.IsActive));
    }
}

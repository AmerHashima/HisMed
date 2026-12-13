using HIS.Core.Application.Currencies.Commands;
using HIS.Core.Contracts;
using HIS.Core.Domain;
using HIS.SharedKernel;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Core.Application.Currencies.Handlers;

internal sealed class SaveCurrencyHandler(ICoreDbContext db) : IRequestHandler<SaveCurrencyCommand, Result<CurrencyDto>>
{
    public async Task<Result<CurrencyDto>> Handle(SaveCurrencyCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var code = request.Code.Trim().ToUpperInvariant();
        if (await db.Currencies.AnyAsync(item => item.Code == code && item.Id != command.Id, cancellationToken))
            return Result<CurrencyDto>.Failure(CoreErrors.CodeInUse);

        Currency? entity;
        if (command.Id is { } id)
        {
            entity = await db.Currencies.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
            if (entity is null)
                return Result<CurrencyDto>.Failure(CoreErrors.NotFound);
            entity.Update(request.Code, request.NameEn, request.NameAr, request.Symbol, request.DecimalPlaces, request.IsActive);
        }
        else
        {
            entity = new Currency(request.Code, request.NameEn, request.NameAr, request.Symbol, request.DecimalPlaces, request.IsActive);
            db.Currencies.Add(entity);
        }

        await db.SaveChangesAsync(cancellationToken);
        return Result<CurrencyDto>.Success(new(
            entity.Id, entity.Code, entity.NameEn, entity.NameAr, entity.Symbol, entity.DecimalPlaces, entity.IsActive));
    }
}

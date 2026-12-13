using HIS.Core.Application.Countries.Commands;
using HIS.Core.Contracts;
using HIS.Core.Domain;
using HIS.SharedKernel;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Core.Application.Countries.Handlers;

internal sealed class SaveCountryHandler(ICoreDbContext db) : IRequestHandler<SaveCountryCommand, Result<CountryDto>>
{
    public async Task<Result<CountryDto>> Handle(SaveCountryCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var code = request.Code.Trim().ToUpperInvariant();
        if (await db.Countries.AnyAsync(item => item.Code == code && item.Id != command.Id, cancellationToken))
            return Result<CountryDto>.Failure(CoreErrors.CodeInUse);

        Country? entity;
        if (command.Id is { } id)
        {
            entity = await db.Countries.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
            if (entity is null)
                return Result<CountryDto>.Failure(CoreErrors.NotFound);
            entity.Update(request.Code, request.NameEn, request.NameAr, request.IsActive);
        }
        else
        {
            entity = new Country(request.Code, request.NameEn, request.NameAr, request.IsActive);
            db.Countries.Add(entity);
        }

        await db.SaveChangesAsync(cancellationToken);
        return Result<CountryDto>.Success(new(entity.Id, entity.Code, entity.NameEn, entity.NameAr, entity.IsActive));
    }
}

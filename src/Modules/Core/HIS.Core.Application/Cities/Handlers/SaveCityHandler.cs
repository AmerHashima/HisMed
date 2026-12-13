using HIS.Core.Application.Cities.Commands;
using HIS.Core.Contracts;
using HIS.Core.Domain;
using HIS.SharedKernel;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HIS.Core.Application.Cities.Handlers;

internal sealed class SaveCityHandler(ICoreDbContext db) : IRequestHandler<SaveCityCommand, Result<CityDto>>
{
    public async Task<Result<CityDto>> Handle(SaveCityCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var code = request.Code.Trim().ToUpperInvariant();
        if (!await db.Countries.AnyAsync(item => item.Id == request.CountryId, cancellationToken))
            return Result<CityDto>.Failure(CoreErrors.CountryNotFound);
        if (await db.Cities.AnyAsync(item => item.Code == code && item.CountryId == request.CountryId && item.Id != command.Id, cancellationToken))
            return Result<CityDto>.Failure(CoreErrors.CodeInUse);

        City? entity;
        if (command.Id is { } id)
        {
            entity = await db.Cities.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
            if (entity is null)
                return Result<CityDto>.Failure(CoreErrors.NotFound);
            entity.Update(request.CountryId, request.Code, request.NameEn, request.NameAr, request.IsActive);
        }
        else
        {
            entity = new City(request.CountryId, request.Code, request.NameEn, request.NameAr, request.IsActive);
            db.Cities.Add(entity);
        }

        await db.SaveChangesAsync(cancellationToken);
        return Result<CityDto>.Success(new(
            entity.Id, entity.CountryId, entity.Code, entity.NameEn, entity.NameAr, entity.IsActive));
    }
}

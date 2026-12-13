using HIS.Contracts;
using HIS.Core.Application;
using HIS.Core.Application.Cities.Commands;
using HIS.Core.Application.Cities.Queries;
using HIS.Core.Application.Countries.Commands;
using HIS.Core.Application.Countries.Queries;
using HIS.Core.Application.Currencies.Commands;
using HIS.Core.Application.Currencies.Queries;
using HIS.Core.Application.NumberSequences.Commands;
using HIS.Core.Application.NumberSequences.Queries;
using HIS.Core.Application.TaxCodes.Commands;
using HIS.Core.Application.TaxCodes.Queries;
using HIS.Core.Contracts;
using HIS.Core.Infrastructure.Persistence;
using HIS.Core.Infrastructure.Services;
using HIS.Infrastructure.Common;
using HIS.Infrastructure.Common.Modules;
using HIS.Infrastructure.Common.Web;
using HIS.Security.Contracts;
using MediatR;

namespace HIS.Core.Infrastructure;

public static class CoreModule
{
    public static IServiceCollection AddCoreModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddModuleApplication(typeof(ICoreDbContext).Assembly);
        services.AddModuleDbContext<CoreDbContext>(configuration, CoreDbContext.Schema);
        services.AddModuleSeeder<CoreSeeder>();

        services.AddScoped<ICoreDbContext>(provider => provider.GetRequiredService<CoreDbContext>());
        services.AddScoped<ICoreReferenceService, CoreReferenceService>();
        services.AddScoped<INumberSequenceService, NumberSequenceService>();
        return services;
    }

    public static IEndpointRouteBuilder MapCoreEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var countries = endpoints.MapGroup("/api/v1/countries").WithTags("Core");
        countries.MapGet("", async ([AsParameters] PageRequest page, bool? includeInactive, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.Ok(await sender.Send(new GetCountriesQuery(page, includeInactive ?? false), ct)))
            .RequireAuthorization(Permissions.GeographyView);
        countries.MapPost("", async (SaveCountryRequest request, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.From(await sender.Send(new SaveCountryCommand(null, request), ct)))
            .ValidateBody<SaveCountryRequest>().RequireAuthorization(Permissions.GeographyManage);
        countries.MapPut("/{id:guid}", async (Guid id, SaveCountryRequest request, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.From(await sender.Send(new SaveCountryCommand(id, request), ct)))
            .ValidateBody<SaveCountryRequest>().RequireAuthorization(Permissions.GeographyManage);

        var cities = endpoints.MapGroup("/api/v1/cities").WithTags("Core");
        cities.MapGet("", async ([AsParameters] PageRequest page, bool? includeInactive, Guid? countryId, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.Ok(await sender.Send(new GetCitiesQuery(page, includeInactive ?? false, countryId), ct)))
            .RequireAuthorization(Permissions.GeographyView);
        cities.MapPost("", async (SaveCityRequest request, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.From(await sender.Send(new SaveCityCommand(null, request), ct)))
            .ValidateBody<SaveCityRequest>().RequireAuthorization(Permissions.GeographyManage);
        cities.MapPut("/{id:guid}", async (Guid id, SaveCityRequest request, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.From(await sender.Send(new SaveCityCommand(id, request), ct)))
            .ValidateBody<SaveCityRequest>().RequireAuthorization(Permissions.GeographyManage);

        var currencies = endpoints.MapGroup("/api/v1/currencies").WithTags("Core");
        currencies.MapGet("", async ([AsParameters] PageRequest page, bool? includeInactive, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.Ok(await sender.Send(new GetCurrenciesQuery(page, includeInactive ?? false), ct)))
            .RequireAuthorization(Permissions.CurrenciesView);
        currencies.MapPost("", async (SaveCurrencyRequest request, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.From(await sender.Send(new SaveCurrencyCommand(null, request), ct)))
            .ValidateBody<SaveCurrencyRequest>().RequireAuthorization(Permissions.CurrenciesManage);
        currencies.MapPut("/{id:guid}", async (Guid id, SaveCurrencyRequest request, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.From(await sender.Send(new SaveCurrencyCommand(id, request), ct)))
            .ValidateBody<SaveCurrencyRequest>().RequireAuthorization(Permissions.CurrenciesManage);

        var taxCodes = endpoints.MapGroup("/api/v1/tax-codes").WithTags("Core");
        taxCodes.MapGet("", async ([AsParameters] PageRequest page, bool? includeInactive, Guid? countryId, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.Ok(await sender.Send(new GetTaxCodesQuery(page, includeInactive ?? false, countryId), ct)))
            .RequireAuthorization(Permissions.TaxCodesView);
        taxCodes.MapPost("", async (SaveTaxCodeRequest request, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.From(await sender.Send(new SaveTaxCodeCommand(null, request), ct)))
            .ValidateBody<SaveTaxCodeRequest>().RequireAuthorization(Permissions.TaxCodesManage);
        taxCodes.MapPut("/{id:guid}", async (Guid id, SaveTaxCodeRequest request, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.From(await sender.Send(new SaveTaxCodeCommand(id, request), ct)))
            .ValidateBody<SaveTaxCodeRequest>().RequireAuthorization(Permissions.TaxCodesManage);

        var sequences = endpoints.MapGroup("/api/v1/number-sequences").WithTags("Core");
        sequences.MapGet("", async ([AsParameters] PageRequest page, bool? includeInactive, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.Ok(await sender.Send(new GetNumberSequencesQuery(page, includeInactive ?? false), ct)))
            .RequireAuthorization(Permissions.NumberSequencesView);
        sequences.MapPost("", async (SaveNumberSequenceRequest request, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.From(await sender.Send(new SaveNumberSequenceCommand(null, request), ct)))
            .ValidateBody<SaveNumberSequenceRequest>().RequireAuthorization(Permissions.NumberSequencesManage);
        sequences.MapPut("/{id:guid}", async (Guid id, SaveNumberSequenceRequest request, ISender sender, CancellationToken ct) =>
                ApiHttpResponses.From(await sender.Send(new SaveNumberSequenceCommand(id, request), ct)))
            .ValidateBody<SaveNumberSequenceRequest>().RequireAuthorization(Permissions.NumberSequencesManage);

        return endpoints;
    }
}

using HIS.Clinical.Application.Abstractions;
using HIS.Clinical.Application.Mappings;
using HIS.Clinical.Infrastructure.Persistence;
using HIS.Clinical.Infrastructure.Persistence.Repositories;
using HIS.Infrastructure.Common.Modules;

namespace HIS.Clinical.Infrastructure;

public static class ClinicalModule
{
    public static IServiceCollection AddClinicalModule(this IServiceCollection services)
    {
        services.AddModuleApplication(typeof(EncounterProfile).Assembly);
        services.AddModuleModel<ClinicalModelConfiguration>();
        services.AddModuleControllers(typeof(ClinicalModule).Assembly);

        services.AddScoped<IDiagonsisRepository, DiagonsisRepository>();
        services.AddScoped<IEmrRepository, EmrRepository>();
        services.AddScoped<IEncounterRepository, EncounterRepository>();
        services.AddScoped<IPrescriptionRepository, PrescriptionRepository>();

        return services;
    }
}

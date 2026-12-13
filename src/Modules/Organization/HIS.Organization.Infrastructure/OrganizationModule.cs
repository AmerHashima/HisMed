using HIS.Infrastructure.Common.Modules;
using HIS.Organization.Application.Abstractions;
using HIS.Organization.Application.Mappings;
using HIS.Organization.Infrastructure.Persistence;
using HIS.Organization.Infrastructure.Persistence.Repositories;

namespace HIS.Organization.Infrastructure;

public static class OrganizationModule
{
    public static IServiceCollection AddOrganizationModule(this IServiceCollection services)
    {
        services.AddModuleApplication(typeof(HospitalBranchProfile).Assembly);
        services.AddModuleModel<OrganizationModelConfiguration>();
        services.AddModuleControllers(typeof(OrganizationModule).Assembly);

        services.AddScoped<IHospitalBranchRepository, HospitalBranchRepository>();
        services.AddScoped<ISpecialtyRepository, SpecialtyRepository>();

        return services;
    }
}

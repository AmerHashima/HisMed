using HIS.Infrastructure.Common.Modules;
using HIS.Organization.Application.Abstractions;
using HIS.Organization.Application.Mappings;
using HIS.Organization.Contracts;
using HIS.Organization.Infrastructure.Persistence;
using HIS.Organization.Infrastructure.Persistence.Repositories;
using HIS.Organization.Infrastructure.Services;

namespace HIS.Organization.Infrastructure;

public static class OrganizationModule
{
    public static IServiceCollection AddOrganizationModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddModuleApplication(typeof(HospitalBranchProfile).Assembly);
        services.AddModuleModel<OrganizationModelConfiguration>();
        services.AddModuleDbContext<OrganizationDbContext>(configuration, OrganizationDbContext.Schema);
        services.AddModuleControllers(typeof(OrganizationModule).Assembly);

        services.AddScoped<IOrganizationDbContext>(provider => provider.GetRequiredService<OrganizationDbContext>());
        services.AddScoped<IHospitalBranchRepository, HospitalBranchRepository>();
        services.AddScoped<ISpecialtyRepository, SpecialtyRepository>();
        services.AddScoped<IBranchAccessService, BranchAccessService>();
        services.AddScoped<IBranchReferenceService, BranchAccessService>();

        return services;
    }

    public static IEndpointRouteBuilder MapOrganizationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        OrganizationEndpointMappings.Map(endpoints);
        return endpoints;
    }
}

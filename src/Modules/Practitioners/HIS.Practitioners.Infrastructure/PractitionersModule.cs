using HIS.Infrastructure.Common.Modules;
using HIS.Practitioners.Application.Abstractions;
using HIS.Practitioners.Application.Mappings;
using HIS.Practitioners.Contracts;
using HIS.Practitioners.Infrastructure.Persistence;
using HIS.Practitioners.Infrastructure.Persistence.Repositories;
using HIS.Practitioners.Infrastructure.Services;

namespace HIS.Practitioners.Infrastructure;

public static class PractitionersModule
{
    public static IServiceCollection AddPractitionersModule(this IServiceCollection services)
    {
        services.AddModuleApplication(typeof(DoctorProfile).Assembly);
        services.AddModuleModel<PractitionersModelConfiguration>();
        services.AddModuleControllers(typeof(PractitionersModule).Assembly);

        services.AddScoped<IDoctorAttachmentRepository, DoctorAttachmentRepository>();
        services.AddScoped<IDoctorBranchRepository, DoctorBranchRepository>();
        services.AddScoped<IDoctorRepository, DoctorRepository>();
        services.AddScoped<IPractitionerReferenceService, PractitionerReferenceService>();

        return services;
    }
}

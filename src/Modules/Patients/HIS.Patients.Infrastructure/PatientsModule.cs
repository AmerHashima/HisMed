using HIS.Infrastructure.Common.Modules;
using HIS.Patients.Application.Abstractions;
using HIS.Patients.Application.Mappings;
using HIS.Patients.Contracts;
using HIS.Patients.Infrastructure.Persistence;
using HIS.Patients.Infrastructure.Persistence.Repositories;
using HIS.Patients.Infrastructure.Services;

namespace HIS.Patients.Infrastructure;

public static class PatientsModule
{
    public static IServiceCollection AddPatientsModule(this IServiceCollection services)
    {
        services.AddModuleApplication(typeof(PatientProfile).Assembly);
        services.AddModuleModel<PatientsModelConfiguration>();
        services.AddModuleControllers(typeof(PatientsModule).Assembly);

        services.AddScoped<IPatientAddressRepository, PatientAddressRepository>();
        services.AddScoped<IPatientAttachmentRepository, PatientAttachmentRepository>();
        services.AddScoped<IPatientContactRepository, PatientContactRepository>();
        services.AddScoped<IPatientInsuranceRepository, PatientInsuranceRepository>();
        services.AddScoped<IPatientRepository, PatientRepository>();
        services.AddScoped<IPatientValidationService, PatientValidationService>();
        services.AddScoped<IPatientReferenceService, PatientReferenceService>();

        return services;
    }
}

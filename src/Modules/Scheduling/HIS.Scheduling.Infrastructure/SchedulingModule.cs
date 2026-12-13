using HIS.Infrastructure.Common.Modules;
using HIS.Scheduling.Application.Abstractions;
using HIS.Scheduling.Application.Mappings;
using HIS.Scheduling.Infrastructure.Persistence;
using HIS.Scheduling.Infrastructure.Persistence.Repositories;
using HIS.Scheduling.Infrastructure.Services;

namespace HIS.Scheduling.Infrastructure;

public static class SchedulingModule
{
    public static IServiceCollection AddSchedulingModule(this IServiceCollection services)
    {
        services.AddModuleApplication(typeof(AppointmentProfile).Assembly);
        services.AddModuleModel<SchedulingModelConfiguration>();
        services.AddModuleControllers(typeof(SchedulingModule).Assembly);

        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<IDoctorScheduleMasterRepository, DoctorScheduleMasterRepository>();
        services.AddScoped<IDoctorscheduelExceptionRepository, DoctorScheduelExceptionRepository>();
        services.AddScoped<IDoctorScheduleValidationService, DoctorScheduleValidationService>();

        return services;
    }
}

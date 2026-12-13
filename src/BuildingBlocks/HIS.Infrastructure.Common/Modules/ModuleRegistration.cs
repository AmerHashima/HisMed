using System.Reflection;
using FluentValidation;
using HIS.Application.Common;
using HIS.Application.Common.Querying;
using HIS.Infrastructure.Common.Persistence;
using HIS.Infrastructure.Common.Querying;
using MediatR;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HIS.Infrastructure.Common.Modules;

public static class ModuleRegistration
{
    /// <summary>Registers the handlers, validators and mapping profiles of a module's Application assembly.</summary>
    public static IServiceCollection AddModuleApplication(this IServiceCollection services, Assembly assembly)
    {
        services.AddMediatR(configuration => configuration.RegisterServicesFromAssembly(assembly));
        services.TryAddEnumerable(ServiceDescriptor.Transient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>)));
        services.AddValidatorsFromAssembly(assembly);
        services.AddAutoMapper(_ => { }, assembly);
        services.TryAddScoped<IQueryBuilderService, QueryBuilderService>();
        return services;
    }

    /// <summary>Adds the module's tables to the shared <see cref="HISDbContext"/>.</summary>
    public static IServiceCollection AddModuleModel<TConfiguration>(this IServiceCollection services)
        where TConfiguration : class, IModuleModelConfiguration
    {
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IModuleModelConfiguration, TConfiguration>());
        return services;
    }

    /// <summary>Registers a startup seeder. Seeders run in module registration order.</summary>
    public static IServiceCollection AddModuleSeeder<TSeeder>(this IServiceCollection services)
        where TSeeder : class, IModuleDataSeeder
    {
        services.TryAddEnumerable(ServiceDescriptor.Scoped<IModuleDataSeeder, TSeeder>());
        return services;
    }

    /// <summary>Exposes the MVC controllers that still live in a module's Infrastructure assembly.</summary>
    public static IServiceCollection AddModuleControllers(this IServiceCollection services, Assembly assembly)
    {
        services.AddControllers().AddApplicationPart(assembly);
        return services;
    }
}

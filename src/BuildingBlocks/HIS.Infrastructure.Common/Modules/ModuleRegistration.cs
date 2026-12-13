using System.Reflection;
using FluentValidation;
using HIS.Application.Common;
using HIS.Application.Common.Querying;
using HIS.Infrastructure.Common.Persistence;
using HIS.Infrastructure.Common.Querying;
using HIS.Infrastructure.Common.Web;
using HIS.SharedKernel;
using MediatR;
using Microsoft.EntityFrameworkCore;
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

    /// <summary>
    /// Registers a DbContext that the module owns alone, with its own schema and migration history.
    /// Its migrations live in the assembly of <typeparamref name="TContext"/>.
    /// </summary>
    public static IServiceCollection AddModuleDbContext<TContext>(
        this IServiceCollection services,
        IConfiguration configuration,
        string schema)
        where TContext : DbContext
    {
        services.AddCurrentUser();
        services.AddDbContext<TContext>((provider, options) => options
            .UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sql =>
                {
                    sql.MigrationsHistoryTable("__EFMigrationsHistory", schema);
                    sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(30), null);
                })
            .AddInterceptors(provider.GetRequiredService<AuditStampInterceptor>()));
        services.AddSingleton(new ModuleDbContext(typeof(TContext)));
        return services;
    }

    /// <summary>Registers the current user and the interceptor that stamps saved entities with it.</summary>
    public static IServiceCollection AddCurrentUser(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.TryAddScoped<ICurrentUser, HttpCurrentUser>();
        services.TryAddScoped<AuditStampInterceptor>();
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

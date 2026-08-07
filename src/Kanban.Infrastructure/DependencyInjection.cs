using Kanban.Application.Ports;
using Kanban.Domain.Ports;
using Kanban.Infrastructure.Idempotency;
using Kanban.Infrastructure.Options;
using Kanban.Infrastructure.Persistence;
using Kanban.Infrastructure.Persistence.Repositories;
using Kanban.Infrastructure.ProjectMembership;
using Kanban.Infrastructure.Realtime;
using Kanban.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kanban.Infrastructure;

/// <summary>
/// Registro de servicios de la capa de infraestructura (Articulo 4).
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra opciones, persistencia, autenticacion y tiempo real.
    /// </summary>
    /// <param name="services">Coleccion de servicios.</param>
    /// <param name="configuration">Configuracion de la aplicacion.</param>
    /// <returns>La misma coleccion, para encadenar.</returns>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddTypedOptions(configuration);

        services.AddDbContext<KanbanDbContext>((provider, builder) =>
        {
            var options = provider.GetRequiredService<
                Microsoft.Extensions.Options.IOptions<PostgresOptions>>().Value;

            builder.UseNpgsql(options.ConnectionString);
        });

        services.AddSingleton(TimeProvider.System);
        services.AddMemoryCache();

        // Repositorios de dominio (puertos implementados en infraestructura)
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProjectMembershipValidator, ProjectMembershipValidator>();
        services.AddScoped<ITareaRepository, TareaRepository>();
        services.AddScoped<IPrioridadRepository, PrioridadRepository>();
        services.AddScoped<IColumnaRepository, ColumnaRepository>();
        services.AddScoped<IProyectoRepository, ProyectoRepository>();

        // Almacenamiento de Idempotency-Key (puerto de aplicación)
        services.AddScoped<IIdempotencyKeyStore, IdempotencyKeyStore>();

        // Servicios de caché e idempotencia (HU-003: Gestión de Columnas)
        services.AddScoped<IdempotencyCache>();

        // Otros servicios
        services.AddScoped<IRealtimeNotifier, SignalRRealtimeNotifier>();

        return services;
    }

    /// <summary>
    /// Enlaza y valida las clases de opciones fuertemente tipadas.
    /// </summary>
    /// <remarks>
    /// <c>ValidateOnStart</c> es lo que convierte una configuracion ausente o invalida en un
    /// fallo de arranque en vez de una excepcion en la primera peticion (FR-009).
    /// </remarks>
    /// <param name="services">Coleccion de servicios.</param>
    /// <param name="configuration">Configuracion de la aplicacion.</param>
    /// <returns>La misma coleccion, para encadenar.</returns>
    private static IServiceCollection AddTypedOptions(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<PostgresOptions>()
            .Bind(configuration.GetSection(PostgresOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        return services;
    }
}

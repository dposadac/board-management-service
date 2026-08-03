using Kanban.Application.UseCases;
using Microsoft.Extensions.DependencyInjection;

namespace Kanban.Application;

/// <summary>
/// Registro de servicios de la capa de aplicacion (Articulo 4).
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra los casos de uso de la aplicacion.
    /// </summary>
    /// <param name="services">Coleccion de servicios.</param>
    /// <returns>La misma coleccion, para encadenar.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<LoginUseCase>();

        return services;
    }
}

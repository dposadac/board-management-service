using FluentValidation;
using Kanban.Application.DTOs;
using Kanban.Application.UseCases;
using Kanban.Application.Validators;
using Microsoft.Extensions.DependencyInjection;

namespace Kanban.Application;

/// <summary>
/// Registro de servicios de la capa de aplicacion (Articulo 4).
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra los validadores y casos de uso de la aplicacion.
    /// </summary>
    /// <param name="services">Coleccion de servicios.</param>
    /// <returns>La misma coleccion, para encadenar.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Validators: CreateTaskValidator se resuelve por su interfaz (un unico consumidor,
        // CreateTaskController). UpdateTaskValidator reutiliza el mismo CreateTaskDto (PUT es
        // reemplazo completo con los mismos campos) pero se registra por su tipo concreto para
        // no colisionar con CreateTaskValidator al resolver IValidator<CreateTaskDto>.
        services.AddScoped<IValidator<CreateTaskDto>, CreateTaskValidator>();
        services.AddScoped<UpdateTaskValidator>();

        // Validadores de columnas (HU-003)
        services.AddScoped<CreateColumnValidator>();
        services.AddScoped<UpdateColumnValidator>();

        // Casos de uso
        services.AddScoped<CreateTaskUseCase>();
        services.AddScoped<ListTasksUseCase>();
        services.AddScoped<UpdateTaskUseCase>();
        services.AddScoped<DeleteTaskUseCase>();

        // Casos de uso de columnas (HU-003)
        services.AddScoped<CreateColumnUseCase>();
        services.AddScoped<ListColumnsUseCase>();
        services.AddScoped<UpdateColumnUseCase>();
        services.AddScoped<DeleteColumnUseCase>();

        return services;
    }
}

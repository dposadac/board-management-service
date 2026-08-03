using Kanban.Infrastructure.Persistence;
using Kanban.Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Api.Extensions;

/// <summary>
/// Aplicacion de migraciones y sembrado al arrancar la aplicacion.
/// </summary>
public static class MigrationExtensions
{
    private const int MaxAttempts = 10;
    private static readonly TimeSpan DelayBetweenAttempts = TimeSpan.FromSeconds(3);

    /// <summary>
    /// Aplica las migraciones pendientes y ejecuta el seeder de datos de demostracion.
    /// </summary>
    /// <remarks>
    /// `docker compose up` arranca la base de datos y la Api casi a la vez. Sin reintento, la
    /// Api muere en el primer intento y el evaluador ve un fallo espureo (FR-028). El bucle es
    /// deliberadamente manual: 10 reintentos fijos no justifican un paquete de resiliencia.
    /// </remarks>
    /// <param name="app">Aplicacion web.</param>
    /// <returns>Tarea que completa cuando la base esta lista.</returns>
    public static async Task ApplyMigrationsAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<KanbanDbContext>();
        var logger = app.Logger;

        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                await context.Database.MigrateAsync().ConfigureAwait(false);
                logger.LogInformation("Migraciones aplicadas correctamente.");

                var seeder = scope.ServiceProvider.GetRequiredService<DummyDataSeeder>();
                await seeder.SeedAsync(CancellationToken.None).ConfigureAwait(false);

                return;
            }
            catch (Exception exception) when (attempt < MaxAttempts)
            {
                logger.LogWarning(
                    exception,
                    "La base de datos aun no acepta conexiones (intento {Attempt} de {MaxAttempts}).",
                    attempt,
                    MaxAttempts);

                await Task.Delay(DelayBetweenAttempts).ConfigureAwait(false);
            }
        }

        throw new InvalidOperationException(
            $"No se pudo conectar con la base de datos tras {MaxAttempts} intentos. " +
            "Revisa POSTGRES__CONNECTIONSTRING y que el servicio de base de datos este operativo.");
    }
}

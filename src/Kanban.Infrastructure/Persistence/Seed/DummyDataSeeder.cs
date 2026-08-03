using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Kanban.Infrastructure.Persistence.Seed;

/// <summary>
/// Puebla la base de datos con datos de demostracion en entorno de desarrollo.
/// </summary>
/// <remarks>
/// En la HU-000 este seeder es unicamente el punto de enganche (FR-030b): la guarda de
/// entorno, la comprobacion de idempotencia y la invocacion al arranque quedan operativas y
/// verificables, pero no hay generadores de datos porque Proyecto, Columna y Tarea no existen
/// todavia. Sembrar usuarios aqui duplicaria la migracion SeedInitialUsers y romperia el
/// desacoplamiento que exige el Articulo 6.
/// </remarks>
public sealed class DummyDataSeeder
{
    private readonly KanbanDbContext _context;
    private readonly IHostEnvironment _environment;
    private readonly ILogger<DummyDataSeeder> _logger;

    /// <summary>
    /// Inicializa una nueva instancia de <see cref="DummyDataSeeder"/>.
    /// </summary>
    /// <param name="context">Contexto de EF Core.</param>
    /// <param name="environment">Entorno de ejecucion.</param>
    /// <param name="logger">Registro de eventos.</param>
    public DummyDataSeeder(KanbanDbContext context, IHostEnvironment environment, ILogger<DummyDataSeeder> logger)
    {
        _context = context;
        _environment = environment;
        _logger = logger;
    }

    /// <summary>
    /// Ejecuta el sembrado de datos de demostracion si procede.
    /// </summary>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>Tarea que completa cuando el sembrado ha terminado o se ha omitido.</returns>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        if (!_environment.IsDevelopment())
        {
            _logger.LogInformation("Seeder de datos dummy omitido: el entorno no es Development.");
            return;
        }

        if (await HasDemoDataAsync(cancellationToken).ConfigureAwait(false))
        {
            _logger.LogInformation("Seeder de datos dummy omitido: la base ya contiene datos de demostracion.");
            return;
        }

        var seededUsers = await _context.Users.CountAsync(cancellationToken).ConfigureAwait(false);

        _logger.LogInformation(
            "Seeder de datos dummy operativo sin generadores (HU-000). Usuarios sembrados por " +
            "migracion: {SeededUsers}. Los generadores se activan cuando existan Proyecto, Columna y Tarea.",
            seededUsers);
    }

    /// <summary>
    /// Comprueba si ya existen datos de demostracion, para no duplicarlos entre reinicios.
    /// </summary>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns><c>true</c> si ya hay datos sembrados por este seeder.</returns>
    private Task<bool> HasDemoDataAsync(CancellationToken cancellationToken)
    {
        // La HU-000 no genera datos, asi que no hay nada que detectar todavia. Cuando existan
        // Proyecto, Columna y Tarea, esta comprobacion consultara esas tablas. Los usuarios no
        // cuentan: los siembra la migracion SeedInitialUsers, no este seeder.
        _ = cancellationToken;

        return Task.FromResult(false);
    }
}

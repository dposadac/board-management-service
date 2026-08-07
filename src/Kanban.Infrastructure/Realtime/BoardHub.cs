using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Kanban.Infrastructure.Realtime;

/// <summary>
/// Canal de tiempo real del tablero.
/// </summary>
/// <remarks>
/// En la HU-000 solo gestiona conexiones autenticadas: no expone metodos invocables ni emite
/// eventos de negocio (FR-025). Los eventos llegan con las HUs funcionales del tablero, a
/// traves de <see cref="SignalRRealtimeNotifier"/>.
/// </remarks>
[Authorize]
public sealed class BoardHub : Hub
{
    /// <summary>Nombre de la ruta en la que se mapea el hub.</summary>
    public const string Route = "/hubs/board";
}

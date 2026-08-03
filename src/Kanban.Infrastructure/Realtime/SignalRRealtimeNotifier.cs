using Kanban.Domain.Ports;
using Microsoft.AspNetCore.SignalR;

namespace Kanban.Infrastructure.Realtime;

/// <summary>
/// Implementacion de <see cref="IRealtimeNotifier"/> sobre SignalR.
/// </summary>
/// <remarks>
/// Es una clase distinta de <see cref="BoardHub"/> por necesidad, no por estilo: SignalR crea
/// y destruye una instancia de Hub por invocacion, de modo que un Hub no puede inyectarse en
/// un caso de uso. Emitir fuera de ese ciclo de vida exige <see cref="IHubContext{THub}"/>.
/// </remarks>
public sealed class SignalRRealtimeNotifier : IRealtimeNotifier
{
    private readonly IHubContext<BoardHub> _hub;

    /// <summary>
    /// Inicializa una nueva instancia de <see cref="SignalRRealtimeNotifier"/>.
    /// </summary>
    /// <param name="hub">Contexto del hub del tablero.</param>
    public SignalRRealtimeNotifier(IHubContext<BoardHub> hub)
    {
        _hub = hub;
    }

    /// <inheritdoc />
    public Task NotifyBoardChangedAsync(
        Guid projectId,
        string eventName,
        object payload,
        CancellationToken cancellationToken) =>
        _hub.Clients
            .Group(projectId.ToString())
            .SendAsync(eventName, payload, cancellationToken);
}

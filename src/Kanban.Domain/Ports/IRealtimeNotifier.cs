namespace Kanban.Domain.Ports;

/// <summary>
/// Notificacion de eventos hacia los clientes conectados al tablero.
/// </summary>
/// <remarks>
/// Declarado en Domain para que la capa de aplicacion pueda depender de el sin conocer el
/// mecanismo concreto (SignalR). En la HU-000 no se emite ningun evento de negocio (FR-025):
/// los metodos de dominio se añaden con las HUs funcionales del tablero.
/// </remarks>
public interface IRealtimeNotifier
{
    /// <summary>
    /// Notifica a los clientes suscritos a un proyecto que su tablero ha cambiado.
    /// </summary>
    /// <param name="projectId">Proyecto afectado.</param>
    /// <param name="eventName">Nombre del evento de negocio.</param>
    /// <param name="payload">Datos del evento.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>Tarea que completa cuando la notificacion se ha despachado.</returns>
    Task NotifyBoardChangedAsync(
        Guid projectId,
        string eventName,
        object payload,
        CancellationToken cancellationToken);
}

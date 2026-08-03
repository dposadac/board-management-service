using Kanban.Domain.Entities;
using Kanban.Domain.ValueObjects;

namespace Kanban.Domain.Ports;

/// <summary>
/// Emision de tokens de acceso para usuarios autenticados.
/// </summary>
public interface ITokenProvider
{
    /// <summary>
    /// Emite un token de acceso para el usuario indicado.
    /// </summary>
    /// <param name="user">Usuario ya autenticado.</param>
    /// <returns>Token firmado y su vencimiento.</returns>
    IssuedToken Issue(User user);
}

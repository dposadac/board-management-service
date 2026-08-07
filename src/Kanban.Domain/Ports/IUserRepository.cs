using Kanban.Domain.Entities;

namespace Kanban.Domain.Ports;

/// <summary>
/// Acceso de solo lectura a los usuarios. Expone unicamente lo que el inicio de sesion
/// necesita: añadir operaciones "por si acaso" violaria el Principio VI.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Busca un usuario por su correo de inicio de sesion.
    /// </summary>
    /// <param name="email">Correo a buscar.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>El usuario, o <c>null</c> si no existe.</returns>
    Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken);

    /// <summary>
    /// Verifica si existe un usuario con el identificador dado.
    /// </summary>
    /// <param name="id">Identificador del usuario.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns><c>true</c> si existe una fila con ese identificador.</returns>
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);
}

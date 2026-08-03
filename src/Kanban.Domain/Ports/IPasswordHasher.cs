namespace Kanban.Domain.Ports;

/// <summary>
/// Derivacion y verificacion de contraseñas.
/// </summary>
public interface IPasswordHasher
{
    /// <summary>
    /// Deriva el hash de una contraseña en claro.
    /// </summary>
    /// <param name="password">Contraseña en claro.</param>
    /// <returns>Hash almacenable.</returns>
    string Hash(string password);

    /// <summary>
    /// Verifica una contraseña contra un hash almacenado.
    /// </summary>
    /// <param name="password">Contraseña en claro.</param>
    /// <param name="hash">Hash almacenado.</param>
    /// <returns><c>true</c> si coinciden.</returns>
    bool Verify(string password, string hash);
}

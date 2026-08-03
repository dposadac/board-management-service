namespace Kanban.Domain.Entities;

/// <summary>
/// Persona que puede autenticarse en FlowBoard.
/// </summary>
public sealed class User
{
    /// <summary>
    /// Inicializa una nueva instancia de la clase <see cref="User"/>.
    /// </summary>
    /// <param name="id">Identificador unico.</param>
    /// <param name="email">Identificador de inicio de sesion. Debe ser unico.</param>
    /// <param name="displayName">Nombre para mostrar.</param>
    /// <param name="passwordHash">Hash de la contraseña. Nunca la contraseña en claro.</param>
    /// <param name="createdAt">Momento de creacion, en UTC.</param>
    public User(Guid id, string email, string displayName, string passwordHash, DateTimeOffset createdAt)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("El identificador del usuario no puede estar vacio.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("El correo del usuario es obligatorio.", nameof(email));
        }

        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException("El nombre para mostrar es obligatorio.", nameof(displayName));
        }

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("El hash de la contraseña es obligatorio.", nameof(passwordHash));
        }

        Id = id;
        Email = email;
        DisplayName = displayName;
        PasswordHash = passwordHash;
        CreatedAt = createdAt;
    }

    /// <summary>
    /// Constructor sin parametros requerido por el materializador de EF Core. No debe usarse
    /// desde codigo de aplicacion: omite las invariantes del constructor publico.
    /// </summary>
    private User()
    {
        Email = string.Empty;
        DisplayName = string.Empty;
        PasswordHash = string.Empty;
    }

    /// <summary>Gets el identificador unico del usuario.</summary>
    public Guid Id { get; private set; }

    /// <summary>Gets el correo con el que el usuario inicia sesion.</summary>
    public string Email { get; private set; }

    /// <summary>Gets el nombre para mostrar en la interfaz.</summary>
    public string DisplayName { get; private set; }

    /// <summary>Gets el hash de la contraseña. Nunca sale de la capa de infraestructura.</summary>
    public string PasswordHash { get; private set; }

    /// <summary>Gets el momento de creacion del usuario, en UTC.</summary>
    public DateTimeOffset CreatedAt { get; private set; }
}

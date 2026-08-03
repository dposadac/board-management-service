namespace Kanban.Domain.ValueObjects;

/// <summary>
/// Token de acceso emitido para un usuario autenticado, junto con su vencimiento.
/// </summary>
/// <param name="AccessToken">Token firmado.</param>
/// <param name="ExpiresAt">Momento de vencimiento, en UTC.</param>
public readonly record struct IssuedToken(string AccessToken, DateTimeOffset ExpiresAt);

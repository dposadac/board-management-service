using System;
using System.Linq;
using Kanban.Domain.Entities;

namespace Kanban.Domain.Tests.Entities;

/// <summary>
/// Invariantes del constructor de <see cref="User"/>. Es logica de dominio, por lo que el
/// Principio II exige que estas pruebas existan antes que la implementacion.
/// </summary>
public sealed class UserTests
{
    private const string ValidEmail = "admin@flowboard.com";
    private const string ValidDisplayName = "Administrador";
    private const string ValidHash = "$2a$12$abcdefghijklmnopqrstuv";

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Given_EmptyEmail_When_ConstructingUser_Then_ThrowsDomainException(string email)
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var act = () => new User(id, email, ValidDisplayName, ValidHash, DateTimeOffset.UtcNow);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Given_EmptyDisplayName_When_ConstructingUser_Then_ThrowsDomainException()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var act = () => new User(id, ValidEmail, "  ", ValidHash, DateTimeOffset.UtcNow);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Given_EmptyPasswordHash_When_ConstructingUser_Then_ThrowsDomainException()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var act = () => new User(id, ValidEmail, ValidDisplayName, string.Empty, DateTimeOffset.UtcNow);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Given_ValidData_When_ConstructingUser_Then_ExposesReadOnlyState()
    {
        // Arrange
        var id = Guid.NewGuid();
        var createdAt = DateTimeOffset.UtcNow;

        // Act
        var user = new User(id, ValidEmail, ValidDisplayName, ValidHash, createdAt);

        // Assert
        Assert.Equal(id, user.Id);
        Assert.Equal(ValidEmail, user.Email);
        Assert.Equal(ValidDisplayName, user.DisplayName);
        Assert.Equal(ValidHash, user.PasswordHash);
        Assert.Equal(createdAt, user.CreatedAt);

        var settableProperties = typeof(User)
            .GetProperties()
            .Where(property => property.SetMethod is { IsPublic: true })
            .Select(property => property.Name)
            .ToArray();

        Assert.True(
            settableProperties.Length == 0,
            $"User no debe exponer setters publicos. Encontrados: {string.Join(", ", settableProperties)}");
    }
}

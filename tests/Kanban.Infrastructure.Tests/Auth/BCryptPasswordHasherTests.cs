using System;
using Kanban.Infrastructure.Auth;
using Kanban.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace Kanban.Infrastructure.Tests.Auth;

/// <summary>
/// Cubre FR-013 y la mitigacion de R-001. Sin estas pruebas, la truncacion de BCrypt a 72
/// bytes seria invisible: dos contraseñas que compartan sus primeros 72 bytes autenticarian
/// la misma cuenta sin sintoma alguno.
/// </summary>
public sealed class BCryptPasswordHasherTests
{
    private const string Pepper = "pepper-de-desarrollo-para-pruebas";

    [Fact]
    public void Given_PasswordLongerThan72Bytes_When_Hashing_Then_DistinctPasswordsProduceDistinctHashes()
    {
        // Arrange
        var hasher = CreateHasher(Pepper);
        var commonPrefix = new string('a', 72);
        var first = commonPrefix + "PRIMERA";
        var second = commonPrefix + "SEGUNDA";

        // Act
        var firstHash = hasher.Hash(first);
        var secondHash = hasher.Hash(second);

        // Assert
        Assert.True(hasher.Verify(first, firstHash));
        Assert.True(hasher.Verify(second, secondHash));
        Assert.False(
            hasher.Verify(second, firstHash),
            "El pre-hash HMAC debe evitar que BCrypt trunque a 72 bytes y confunda ambas contraseñas.");
    }

    [Fact]
    public void Given_SamePassword_When_HashingTwice_Then_ProducesDifferentHashesThatBothVerify()
    {
        // Arrange
        var hasher = CreateHasher(Pepper);
        const string password = "clave-de-prueba";

        // Act
        var firstHash = hasher.Hash(password);
        var secondHash = hasher.Hash(password);

        // Assert
        Assert.NotEqual(firstHash, secondHash);
        Assert.True(hasher.Verify(password, firstHash));
        Assert.True(hasher.Verify(password, secondHash));
    }

    [Fact]
    public void Given_HashedPassword_When_VerifyingWithDifferentPepper_Then_VerificationFails()
    {
        // Arrange
        var original = CreateHasher(Pepper);
        var rotated = CreateHasher("pepper-distinto-tras-una-rotacion");
        const string password = "clave-de-prueba";
        var hash = original.Hash(password);

        // Act
        var verifiesWithRotatedPepper = rotated.Verify(password, hash);

        // Assert
        // Documenta de forma ejecutable la restriccion de R-002: rotar el pepper invalida los
        // hashes ya sembrados por la migracion SeedInitialUsers.
        Assert.False(verifiesWithRotatedPepper);
    }

    [Fact]
    public void Given_WrongPassword_When_Verifying_Then_ReturnsFalse()
    {
        // Arrange
        var hasher = CreateHasher(Pepper);
        var hash = hasher.Hash("correcta");

        // Act
        var verified = hasher.Verify("incorrecta", hash);

        // Assert
        Assert.False(verified);
    }

    [Fact]
    public void Given_MalformedHash_When_Verifying_Then_ReturnsFalseInsteadOfThrowing()
    {
        // Arrange
        var hasher = CreateHasher(Pepper);

        // Act
        var verified = hasher.Verify("cualquiera", "esto-no-es-un-hash-bcrypt");

        // Assert
        Assert.False(verified);
    }

    private static BCryptPasswordHasher CreateHasher(string pepper)
    {
        // Cualificado por completo: Kanban.Infrastructure.Options colisiona con
        // Microsoft.Extensions.Options al resolver el nombre corto `Options`.
        var options = Microsoft.Extensions.Options.Options.Create(new HashingOptions
        {
            Pepper = pepper,

            // Coste reducido a proposito: las pruebas no deben tardar segundos por hash.
            WorkFactor = 4,
        });

        return new BCryptPasswordHasher(options);
    }
}

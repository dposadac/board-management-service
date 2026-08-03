using System;
using System.Threading;
using System.Threading.Tasks;
using Kanban.Application.DTOs;
using Kanban.Application.UseCases;
using Kanban.Domain.Entities;
using Kanban.Domain.Ports;
using Kanban.Domain.ValueObjects;
using NSubstitute;

namespace Kanban.Application.Tests.UseCases;

/// <summary>
/// Cubre FR-016, FR-017 y FR-019. Los dobles se aplican unicamente sobre puertos, nunca
/// sobre el dominio (Principio II).
/// </summary>
public sealed class LoginUseCaseTests
{
    private const string KnownEmail = "admin@flowboard.com";
    private const string CorrectPassword = "correcta";
    private const string StoredHash = "$2a$12$hash-almacenado";

    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();
    private readonly ITokenProvider _tokens = Substitute.For<ITokenProvider>();

    [Fact]
    public async Task Given_ValidCredentials_When_LoggingIn_Then_ReturnsTokenWithEightHourExpiry()
    {
        // Arrange
        var issuedAt = DateTimeOffset.UtcNow;
        var expiresAt = issuedAt.AddHours(8);
        var user = CreateUser();
        _users.FindByEmailAsync(KnownEmail, Arg.Any<CancellationToken>()).Returns(user);
        _hasher.Verify(CorrectPassword, StoredHash).Returns(true);
        _tokens.Issue(user).Returns(new IssuedToken("token-firmado", expiresAt));
        var useCase = new LoginUseCase(_users, _hasher, _tokens);

        // Act
        var outcome = await useCase.ExecuteAsync(new LoginRequest(KnownEmail, CorrectPassword), CancellationToken.None);

        // Assert
        Assert.Equal(LoginResult.Success, outcome.Result);
        Assert.NotNull(outcome.Response);
        Assert.Equal("token-firmado", outcome.Response!.AccessToken);
        Assert.Equal(expiresAt, outcome.Response.ExpiresAt);
        Assert.Equal("Administrador", outcome.Response.DisplayName);
    }

    [Fact]
    public async Task Given_WrongPassword_When_LoggingIn_Then_ReturnsAuthenticationFailure()
    {
        // Arrange
        var user = CreateUser();
        _users.FindByEmailAsync(KnownEmail, Arg.Any<CancellationToken>()).Returns(user);
        _hasher.Verify("incorrecta", StoredHash).Returns(false);
        var useCase = new LoginUseCase(_users, _hasher, _tokens);

        // Act
        var outcome = await useCase.ExecuteAsync(new LoginRequest(KnownEmail, "incorrecta"), CancellationToken.None);

        // Assert
        Assert.Equal(LoginResult.InvalidCredentials, outcome.Result);
        Assert.Null(outcome.Response);
        _tokens.DidNotReceive().Issue(Arg.Any<User>());
    }

    [Fact]
    public async Task Given_UnknownUser_When_LoggingIn_Then_ResultIsIndistinguishableFromWrongPassword()
    {
        // Arrange
        _users.FindByEmailAsync("noexiste@flowboard.com", Arg.Any<CancellationToken>()).Returns((User?)null);
        _hasher.Verify(Arg.Any<string>(), Arg.Any<string>()).Returns(false);
        var useCase = new LoginUseCase(_users, _hasher, _tokens);

        // Act
        var outcome = await useCase.ExecuteAsync(
            new LoginRequest("noexiste@flowboard.com", "loquesea"),
            CancellationToken.None);

        // Assert
        Assert.Equal(LoginResult.InvalidCredentials, outcome.Result);
        Assert.Null(outcome.Response);

        // FR-017: el hasher debe ejecutarse igualmente contra un señuelo, de modo que la
        // latencia no revele si el usuario existe.
        _hasher.Received(1).Verify(Arg.Any<string>(), Arg.Any<string>());
    }

    [Theory]
    [InlineData("", "clave")]
    [InlineData("   ", "clave")]
    [InlineData("admin@flowboard.com", "")]
    public async Task Given_EmptyEmailOrPassword_When_LoggingIn_Then_ReturnsValidationFailure(
        string email,
        string password)
    {
        // Arrange
        var useCase = new LoginUseCase(_users, _hasher, _tokens);

        // Act
        var outcome = await useCase.ExecuteAsync(new LoginRequest(email, password), CancellationToken.None);

        // Assert
        Assert.Equal(LoginResult.ValidationError, outcome.Result);
        Assert.Null(outcome.Response);
        await _users.DidNotReceive().FindByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    private static User CreateUser() =>
        new(Guid.NewGuid(), KnownEmail, "Administrador", StoredHash, DateTimeOffset.UtcNow);
}

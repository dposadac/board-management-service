using FluentAssertions;
using Kanban.Application.Ports;
using Kanban.Infrastructure.Idempotency;
using Microsoft.Extensions.Caching.Memory;
using Xunit;

namespace Kanban.Infrastructure.Tests.Idempotency;

/// <summary>
/// Tests para IdempotencyKeyStore (formato Gherkin en inglés + bloques AAA).
/// Pertenece a Kanban.Infrastructure.Tests: prueba una clase concreta de Infrastructure
/// (IMemoryCache), no un caso de uso mockeable por puerto.
/// </summary>
public class IdempotencyKeyStoreTests
{
    [Fact]
    public async Task Given_ResponseCached_When_GettingByKey_Then_ReturnsSameResponse()
    {
        // Arrange
        var cache = new MemoryCache(new MemoryCacheOptions());
        var store = new IdempotencyKeyStore(cache);
        var idempotencyKey = "abc123";
        var response = new IdempotencyResponse
        {
            StatusCode = 201,
            ContentType = "application/json",
            Body = "{\"id\":\"1\",\"title\":\"original\"}",
            CachedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddHours(24),
        };

        await store.SetAsync("tasks", idempotencyKey, response);

        // Act
        var retrieved = await store.GetAsync("tasks", idempotencyKey);

        // Assert
        retrieved.Should().NotBeNull();
        retrieved!.Body.Should().Contain("original");
    }

    [Fact]
    public async Task Given_ResponseCachedWithFingerprint_When_GettingByKey_Then_RoundTripsFingerprint()
    {
        // Arrange
        var cache = new MemoryCache(new MemoryCacheOptions());
        var store = new IdempotencyKeyStore(cache);
        var idempotencyKey = "with-fingerprint";
        var response = new IdempotencyResponse
        {
            StatusCode = 201,
            Body = "{\"id\":\"1\"}",
            RequestFingerprint = "hash-of-original-body",
            CachedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddHours(24),
        };

        await store.SetAsync("tasks", idempotencyKey, response);

        // Act
        var retrieved = await store.GetAsync("tasks", idempotencyKey);

        // Assert
        retrieved.Should().NotBeNull();
        retrieved!.RequestFingerprint.Should().Be("hash-of-original-body");
    }

    [Fact]
    public async Task Given_KeyNeverCached_When_CheckingExistence_Then_ReturnsFalse()
    {
        // Arrange
        var cache = new MemoryCache(new MemoryCacheOptions());
        var store = new IdempotencyKeyStore(cache);

        // Act
        var exists = await store.ExistsAsync("tasks", "never-cached-key");

        // Assert
        exists.Should().BeFalse();
    }
}

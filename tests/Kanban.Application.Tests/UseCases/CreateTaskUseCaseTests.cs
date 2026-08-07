using FluentAssertions;
using Kanban.Application.DTOs;
using Kanban.Application.Ports;
using Kanban.Application.UseCases;
using Kanban.Domain.Entities;
using Kanban.Domain.Ports;
using NSubstitute;
using Xunit;

namespace Kanban.Application.Tests.UseCases;

/// <summary>
/// Tests para CreateTaskUseCase (formato Gherkin en inglés + bloques AAA).
/// </summary>
public class CreateTaskUseCaseTests
{
    private readonly ITareaRepository _tareaRepo = Substitute.For<ITareaRepository>();
    private readonly IColumnaRepository _columnaRepo = Substitute.For<IColumnaRepository>();
    private readonly IProjectMembershipValidator _membershipValidator = Substitute.For<IProjectMembershipValidator>();
    private readonly IIdempotencyKeyStore _idempotencyStore = Substitute.For<IIdempotencyKeyStore>();
    private readonly IRealtimeNotifier _realtimeNotifier = Substitute.For<IRealtimeNotifier>();

    [Fact]
    public async Task Given_ValidTaskData_When_CreatingTask_Then_ReturnsCreatedTaskWithServerGeneratedIdAndCreatedAt()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        var columnId = Guid.NewGuid();
        var dto = ValidDto(columnId);
        var column = new Column(columnId, "To Do", 1, projectId, DateTimeOffset.UtcNow, null);

        _idempotencyStore.GetAsync("tasks", "key-1").Returns((IdempotencyResponse?)null);
        _columnaRepo.GetByIdAsync(columnId, Arg.Any<CancellationToken>()).Returns(column);
        _membershipValidator.CanUserAccessProjectAsync(userId, projectId).Returns(true);
        _tareaRepo.CreateAsync(Arg.Any<ColumnTask>()).Returns(callInfo => callInfo.Arg<ColumnTask>());

        var useCase = CreateUseCase();

        // Act
        var result = await useCase.ExecuteAsync(userId, "key-1", "fingerprint-1", dto, CancellationToken.None);

        // Assert
        result.Outcome.Should().Be(CreateTaskOutcome.Created);
        result.Task.Should().NotBeNull();
        result.Task!.Id.Should().NotBeEmpty();
        result.Task.CreatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(2));
        result.Task.Title.Should().Be(dto.Title);
        result.Task.AssigneeId.Should().Be(dto.AssigneeId);
        await _tareaRepo.Received(1).SaveChangesAsync();
        await _realtimeNotifier.Received(1).NotifyBoardChangedAsync(
            projectId, "task.created", Arg.Any<object>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Given_NewIdempotencyKey_When_CreatingTask_Then_CachesResponseWithFingerprint()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        var columnId = Guid.NewGuid();
        var dto = ValidDto(columnId);
        var column = new Column(columnId, "To Do", 1, projectId, DateTimeOffset.UtcNow, null);

        _idempotencyStore.GetAsync("tasks", "key-2").Returns((IdempotencyResponse?)null);
        _columnaRepo.GetByIdAsync(columnId, Arg.Any<CancellationToken>()).Returns(column);
        _membershipValidator.CanUserAccessProjectAsync(userId, projectId).Returns(true);
        _tareaRepo.CreateAsync(Arg.Any<ColumnTask>()).Returns(callInfo => callInfo.Arg<ColumnTask>());

        var useCase = CreateUseCase();

        // Act
        await useCase.ExecuteAsync(userId, "key-2", "fingerprint-2", dto, CancellationToken.None);

        // Assert
        await _idempotencyStore.Received(1).SetAsync(
            "tasks",
            "key-2",
            Arg.Is<IdempotencyResponse>(r => r.RequestFingerprint == "fingerprint-2" && r.StatusCode == 201));
    }

    [Fact]
    public async Task Given_RepeatedIdempotencyKeySameFingerprint_When_CreatingTask_Then_ReturnsCachedResponseWithoutPersisting()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var dto = ValidDto(Guid.NewGuid());
        var cached = new IdempotencyResponse
        {
            StatusCode = 201,
            Body = "{\"id\":\"cached\"}",
            RequestFingerprint = "same-fingerprint",
        };
        _idempotencyStore.GetAsync("tasks", "key-3").Returns(cached);

        var useCase = CreateUseCase();

        // Act
        var result = await useCase.ExecuteAsync(userId, "key-3", "same-fingerprint", dto, CancellationToken.None);

        // Assert
        result.Outcome.Should().Be(CreateTaskOutcome.Replayed);
        result.CachedBody.Should().Be(cached.Body);
        await _tareaRepo.DidNotReceive().CreateAsync(Arg.Any<ColumnTask>());
    }

    [Fact]
    public async Task Given_RepeatedIdempotencyKeyDifferentFingerprint_When_CreatingTask_Then_ReturnsConflict()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var dto = ValidDto(Guid.NewGuid());
        var cached = new IdempotencyResponse
        {
            StatusCode = 201,
            Body = "{\"id\":\"cached\"}",
            RequestFingerprint = "original-fingerprint",
        };
        _idempotencyStore.GetAsync("tasks", "key-4").Returns(cached);

        var useCase = CreateUseCase();

        // Act
        var result = await useCase.ExecuteAsync(userId, "key-4", "different-fingerprint", dto, CancellationToken.None);

        // Assert
        result.Outcome.Should().Be(CreateTaskOutcome.Conflict);
        await _tareaRepo.DidNotReceive().CreateAsync(Arg.Any<ColumnTask>());
    }

    [Fact]
    public async Task Given_UserNotProjectMember_When_CreatingTask_Then_ReturnsForbidden()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        var columnId = Guid.NewGuid();
        var dto = ValidDto(columnId);
        var column = new Column(columnId, "To Do", 1, projectId, DateTimeOffset.UtcNow, null);

        _idempotencyStore.GetAsync("tasks", "key-5").Returns((IdempotencyResponse?)null);
        _columnaRepo.GetByIdAsync(columnId, Arg.Any<CancellationToken>()).Returns(column);
        _membershipValidator.CanUserAccessProjectAsync(userId, projectId).Returns(false);

        var useCase = CreateUseCase();

        // Act
        var result = await useCase.ExecuteAsync(userId, "key-5", "fingerprint-5", dto, CancellationToken.None);

        // Assert
        result.Outcome.Should().Be(CreateTaskOutcome.Forbidden);
        await _tareaRepo.DidNotReceive().CreateAsync(Arg.Any<ColumnTask>());
    }

    private static CreateTaskDto ValidDto(Guid columnId) => new()
    {
        Title = "Setup database schema",
        Description = "Create PostgreSQL tables for tasks, columns, priorities, users.",
        PriorityId = Guid.NewGuid(),
        AssigneeId = Guid.NewGuid(),
        ColumnId = columnId,
        Order = 1.0m,
    };

    private CreateTaskUseCase CreateUseCase() => new(
        _tareaRepo, _columnaRepo, _membershipValidator, _idempotencyStore, _realtimeNotifier, TimeProvider.System);
}

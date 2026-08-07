using FluentAssertions;
using Kanban.Application.DTOs;
using Kanban.Application.UseCases;
using Kanban.Domain.Entities;
using Kanban.Domain.Ports;
using NSubstitute;
using Xunit;

namespace Kanban.Application.Tests.UseCases;

/// <summary>
/// Tests para DeleteTaskUseCase (formato Gherkin en inglés + bloques AAA).
/// </summary>
public class DeleteTaskUseCaseTests
{
    private readonly ITareaRepository _tareaRepo = Substitute.For<ITareaRepository>();
    private readonly IColumnaRepository _columnaRepo = Substitute.For<IColumnaRepository>();
    private readonly IProjectMembershipValidator _membershipValidator = Substitute.For<IProjectMembershipValidator>();
    private readonly IRealtimeNotifier _realtimeNotifier = Substitute.For<IRealtimeNotifier>();

    [Fact]
    public async Task Given_ExistingTask_When_Deleting_Then_RemovesTaskAndPersistsChanges()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        var columnId = Guid.NewGuid();
        var existing = ExistingTask(taskId, columnId);
        var column = new Column(columnId, "Doing", 1, projectId, DateTimeOffset.UtcNow, null);

        _tareaRepo.GetByIdAsync(taskId, Arg.Any<CancellationToken>()).Returns(existing);
        _columnaRepo.GetByIdAsync(columnId, Arg.Any<CancellationToken>()).Returns(column);
        _membershipValidator.CanUserAccessProjectAsync(userId, projectId).Returns(true);
        _tareaRepo.DeleteAsync(taskId).Returns(true);

        var useCase = CreateUseCase();

        // Act
        var outcome = await useCase.ExecuteAsync(taskId, userId, CancellationToken.None);

        // Assert
        outcome.Should().Be(DeleteTaskOutcome.Deleted);
        await _tareaRepo.Received(1).SaveChangesAsync();
        await _realtimeNotifier.Received(1).NotifyBoardChangedAsync(
            projectId, "task.deleted", Arg.Any<object>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Given_NonexistentId_When_Deleting_Then_ReturnsNotFound()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        _tareaRepo.GetByIdAsync(taskId, Arg.Any<CancellationToken>()).Returns((ColumnTask?)null);

        var useCase = CreateUseCase();

        // Act
        var outcome = await useCase.ExecuteAsync(taskId, userId, CancellationToken.None);

        // Assert
        outcome.Should().Be(DeleteTaskOutcome.NotFound);
        await _tareaRepo.DidNotReceive().DeleteAsync(Arg.Any<Guid>());
    }

    [Fact]
    public async Task Given_AlreadyDeletedTask_When_DeletingAgain_Then_ReturnsNotFoundConsistently()
    {
        // Arrange: la tarea existia al momento de GetByIdAsync pero desaparecio antes del delete
        // (condicion de carrera); DeleteAsync devuelve false en ese caso.
        var taskId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        var columnId = Guid.NewGuid();
        var existing = ExistingTask(taskId, columnId);
        var column = new Column(columnId, "Doing", 1, projectId, DateTimeOffset.UtcNow, null);

        _tareaRepo.GetByIdAsync(taskId, Arg.Any<CancellationToken>()).Returns(existing);
        _columnaRepo.GetByIdAsync(columnId, Arg.Any<CancellationToken>()).Returns(column);
        _membershipValidator.CanUserAccessProjectAsync(userId, projectId).Returns(true);
        _tareaRepo.DeleteAsync(taskId).Returns(false);

        var useCase = CreateUseCase();

        // Act
        var outcome = await useCase.ExecuteAsync(taskId, userId, CancellationToken.None);

        // Assert
        outcome.Should().Be(DeleteTaskOutcome.NotFound);
    }

    [Fact]
    public async Task Given_UserNotProjectMember_When_Deleting_Then_ReturnsForbidden()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        var columnId = Guid.NewGuid();
        var existing = ExistingTask(taskId, columnId);
        var column = new Column(columnId, "Doing", 1, projectId, DateTimeOffset.UtcNow, null);

        _tareaRepo.GetByIdAsync(taskId, Arg.Any<CancellationToken>()).Returns(existing);
        _columnaRepo.GetByIdAsync(columnId, Arg.Any<CancellationToken>()).Returns(column);
        _membershipValidator.CanUserAccessProjectAsync(userId, projectId).Returns(false);

        var useCase = CreateUseCase();

        // Act
        var outcome = await useCase.ExecuteAsync(taskId, userId, CancellationToken.None);

        // Assert
        outcome.Should().Be(DeleteTaskOutcome.Forbidden);
        await _tareaRepo.DidNotReceive().DeleteAsync(Arg.Any<Guid>());
    }

    private static ColumnTask ExistingTask(Guid taskId, Guid columnId) => new(
        taskId,
        "Title",
        "Description",
        Guid.NewGuid(),
        Guid.NewGuid(),
        columnId,
        1.0m,
        DateTimeOffset.UtcNow.AddDays(-1),
        null);

    private DeleteTaskUseCase CreateUseCase() => new(_tareaRepo, _columnaRepo, _membershipValidator, _realtimeNotifier);
}

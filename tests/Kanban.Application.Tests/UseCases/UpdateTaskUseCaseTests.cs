using FluentAssertions;
using Kanban.Application.DTOs;
using Kanban.Application.UseCases;
using Kanban.Domain.Entities;
using Kanban.Domain.Ports;
using NSubstitute;
using Xunit;

namespace Kanban.Application.Tests.UseCases;

/// <summary>
/// Tests para UpdateTaskUseCase (formato Gherkin en inglés + bloques AAA).
/// </summary>
public class UpdateTaskUseCaseTests
{
    private readonly ITareaRepository _tareaRepo = Substitute.For<ITareaRepository>();
    private readonly IColumnaRepository _columnaRepo = Substitute.For<IColumnaRepository>();
    private readonly IProjectMembershipValidator _membershipValidator = Substitute.For<IProjectMembershipValidator>();
    private readonly IRealtimeNotifier _realtimeNotifier = Substitute.For<IRealtimeNotifier>();

    [Fact]
    public async Task Given_ExistingTask_When_Updating_Then_ReturnsUpdatedResponse()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        var columnId = Guid.NewGuid();
        var dto = ValidDto(columnId);
        var column = new Column(columnId, "Doing", 1, projectId, DateTimeOffset.UtcNow, null);
        var existing = ExistingTask(taskId);

        _tareaRepo.GetByIdAsync(taskId, Arg.Any<CancellationToken>()).Returns(existing);
        _columnaRepo.GetByIdAsync(columnId, Arg.Any<CancellationToken>()).Returns(column);
        _membershipValidator.CanUserAccessProjectAsync(userId, projectId).Returns(true);
        _tareaRepo.UpdateAsync(Arg.Any<ColumnTask>()).Returns(callInfo => callInfo.Arg<ColumnTask>());

        var useCase = CreateUseCase();

        // Act
        var result = await useCase.ExecuteAsync(taskId, userId, dto, CancellationToken.None);

        // Assert
        result.Outcome.Should().Be(UpdateTaskOutcome.Updated);
        result.Task.Should().NotBeNull();
        result.Task!.Title.Should().Be(dto.Title);
        result.Task.Id.Should().Be(taskId);
        await _tareaRepo.Received(1).SaveChangesAsync();
        await _realtimeNotifier.Received(1).NotifyBoardChangedAsync(
            projectId, "task.updated", Arg.Any<object>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Given_NonexistentId_When_Updating_Then_ReturnsNotFound()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var dto = ValidDto(Guid.NewGuid());

        _tareaRepo.GetByIdAsync(taskId, Arg.Any<CancellationToken>()).Returns((ColumnTask?)null);

        var useCase = CreateUseCase();

        // Act
        var result = await useCase.ExecuteAsync(taskId, userId, dto, CancellationToken.None);

        // Assert
        result.Outcome.Should().Be(UpdateTaskOutcome.NotFound);
        await _tareaRepo.DidNotReceive().UpdateAsync(Arg.Any<ColumnTask>());
    }

    [Fact]
    public async Task Given_UserNotProjectMember_When_Updating_Then_ReturnsForbidden()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        var columnId = Guid.NewGuid();
        var dto = ValidDto(columnId);
        var column = new Column(columnId, "Doing", 1, projectId, DateTimeOffset.UtcNow, null);
        var existing = ExistingTask(taskId);

        _tareaRepo.GetByIdAsync(taskId, Arg.Any<CancellationToken>()).Returns(existing);
        _columnaRepo.GetByIdAsync(columnId, Arg.Any<CancellationToken>()).Returns(column);
        _membershipValidator.CanUserAccessProjectAsync(userId, projectId).Returns(false);

        var useCase = CreateUseCase();

        // Act
        var result = await useCase.ExecuteAsync(taskId, userId, dto, CancellationToken.None);

        // Assert
        result.Outcome.Should().Be(UpdateTaskOutcome.Forbidden);
        await _tareaRepo.DidNotReceive().UpdateAsync(Arg.Any<ColumnTask>());
    }

    [Fact]
    public async Task Given_SameBodyRepeated_When_Updating_Then_ProducesIdenticalFinalState()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        var columnId = Guid.NewGuid();
        var dto = ValidDto(columnId);
        var column = new Column(columnId, "Doing", 1, projectId, DateTimeOffset.UtcNow, null);
        var existing = ExistingTask(taskId);

        _tareaRepo.GetByIdAsync(taskId, Arg.Any<CancellationToken>()).Returns(existing);
        _columnaRepo.GetByIdAsync(columnId, Arg.Any<CancellationToken>()).Returns(column);
        _membershipValidator.CanUserAccessProjectAsync(userId, projectId).Returns(true);
        _tareaRepo.UpdateAsync(Arg.Any<ColumnTask>()).Returns(callInfo => callInfo.Arg<ColumnTask>());

        var useCase = CreateUseCase();

        // Act
        var firstResult = await useCase.ExecuteAsync(taskId, userId, dto, CancellationToken.None);
        var secondResult = await useCase.ExecuteAsync(taskId, userId, dto, CancellationToken.None);

        // Assert
        firstResult.Task!.Title.Should().Be(secondResult.Task!.Title);
        firstResult.Task.Description.Should().Be(secondResult.Task.Description);
        firstResult.Task.PriorityId.Should().Be(secondResult.Task.PriorityId);
        firstResult.Task.AssigneeId.Should().Be(secondResult.Task.AssigneeId);
        firstResult.Task.ColumnId.Should().Be(secondResult.Task.ColumnId);
        firstResult.Task.Order.Should().Be(secondResult.Task.Order);
    }

    private static CreateTaskDto ValidDto(Guid columnId) => new()
    {
        Title = "Updated title",
        Description = "Updated description",
        PriorityId = Guid.NewGuid(),
        AssigneeId = Guid.NewGuid(),
        ColumnId = columnId,
        Order = 2.0m,
    };

    private static ColumnTask ExistingTask(Guid taskId) => new(
        taskId,
        "Old title",
        "Old description",
        Guid.NewGuid(),
        Guid.NewGuid(),
        Guid.NewGuid(),
        1.0m,
        DateTimeOffset.UtcNow.AddDays(-1),
        null);

    private UpdateTaskUseCase CreateUseCase() => new(
        _tareaRepo, _columnaRepo, _membershipValidator, _realtimeNotifier, TimeProvider.System);
}

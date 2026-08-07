using FluentAssertions;
using Kanban.Application.DTOs;
using Kanban.Application.UseCases;
using Kanban.Domain.Entities;
using Kanban.Domain.Ports;
using NSubstitute;
using Xunit;

namespace Kanban.Application.Tests.UseCases;

/// <summary>
/// Tests para ListTasksUseCase (formato Gherkin en inglés + bloques AAA).
/// </summary>
public class ListTasksUseCaseTests
{
    [Fact]
    public async Task Given_NoFilters_When_ListingTasks_Then_Returns200WithAllAccessibleTasksDefault20()
    {
        // Arrange
        var repository = Substitute.For<ITareaRepository>();
        var membershipValidator = Substitute.For<IProjectMembershipValidator>();
        var userId = Guid.NewGuid();
        var projectId = Guid.NewGuid();

        var tasks = new[] { NewTask("Task 1", projectId), NewTask("Task 2", projectId) }.AsQueryable();
        repository.Query().Returns(tasks);
        membershipValidator.GetAccessibleProjectIdsAsync(userId, Arg.Any<CancellationToken>())
            .Returns(new[] { projectId });

        var useCase = new ListTasksUseCase(repository, membershipValidator);

        // Act
        var result = await useCase.ExecuteAsync(userId, new TaskFilterDto(), CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Total.Should().Be(2);
        result.Page.Should().Be(1);
        result.PageSize.Should().Be(20);
        result.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task Given_UserNotMemberOfMatchingProject_When_Listing_Then_ExcludesThoseTasksFromResults()
    {
        // Arrange
        var repository = Substitute.For<ITareaRepository>();
        var membershipValidator = Substitute.For<IProjectMembershipValidator>();
        var userId = Guid.NewGuid();
        var accessibleProjectId = Guid.NewGuid();
        var foreignProjectId = Guid.NewGuid();

        var tasks = new[]
        {
            NewTask("Mine", accessibleProjectId),
            NewTask("Not mine", foreignProjectId),
        }.AsQueryable();
        repository.Query().Returns(tasks);
        membershipValidator.GetAccessibleProjectIdsAsync(userId, Arg.Any<CancellationToken>())
            .Returns(new[] { accessibleProjectId });

        var useCase = new ListTasksUseCase(repository, membershipValidator);

        // Act
        var result = await useCase.ExecuteAsync(userId, new TaskFilterDto(), CancellationToken.None);

        // Assert
        result.Total.Should().Be(1);
        result.Items.Should().ContainSingle(t => t.Title == "Mine");
    }

    [Fact]
    public async Task Given_FilterByTitle_When_ListingTasks_Then_ReturnsCaseInsensitiveMatch()
    {
        // Arrange
        var repository = Substitute.For<ITareaRepository>();
        var membershipValidator = Substitute.For<IProjectMembershipValidator>();
        var userId = Guid.NewGuid();
        var projectId = Guid.NewGuid();

        var tasks = new[] { NewTask("Fix Login Bug", projectId), NewTask("Add Comments", projectId) }.AsQueryable();
        repository.Query().Returns(tasks);
        membershipValidator.GetAccessibleProjectIdsAsync(userId, Arg.Any<CancellationToken>())
            .Returns(new[] { projectId });

        var useCase = new ListTasksUseCase(repository, membershipValidator);

        // Act
        var result = await useCase.ExecuteAsync(userId, new TaskFilterDto { Title = "login" }, CancellationToken.None);

        // Assert
        result.Items.Should().HaveCount(1);
        result.Items.First().Title.Should().Be("Fix Login Bug");
    }

    [Fact]
    public async Task Given_FilterByPriorityId_When_ListingTasks_Then_ReturnsExactMatch()
    {
        // Arrange
        var repository = Substitute.For<ITareaRepository>();
        var membershipValidator = Substitute.For<IProjectMembershipValidator>();
        var userId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        var priorityId = Guid.NewGuid();

        var tasks = new[]
        {
            NewTask("Task 1", projectId, priorityId),
            NewTask("Task 2", projectId, Guid.NewGuid()),
        }.AsQueryable();
        repository.Query().Returns(tasks);
        membershipValidator.GetAccessibleProjectIdsAsync(userId, Arg.Any<CancellationToken>())
            .Returns(new[] { projectId });

        var useCase = new ListTasksUseCase(repository, membershipValidator);

        // Act
        var result = await useCase.ExecuteAsync(userId, new TaskFilterDto { PriorityId = priorityId }, CancellationToken.None);

        // Assert
        result.Items.Should().HaveCount(1);
        result.Items.First().PriorityId.Should().Be(priorityId);
    }

    [Fact]
    public async Task Given_Page2PageSize10_When_ListingTasks_Then_SkipsFirst10AndReturns10()
    {
        // Arrange
        var repository = Substitute.For<ITareaRepository>();
        var membershipValidator = Substitute.For<IProjectMembershipValidator>();
        var userId = Guid.NewGuid();
        var projectId = Guid.NewGuid();

        var tasks = Enumerable.Range(1, 25)
            .Select(i => NewTask($"Task {i}", projectId, order: i))
            .AsQueryable();
        repository.Query().Returns(tasks);
        membershipValidator.GetAccessibleProjectIdsAsync(userId, Arg.Any<CancellationToken>())
            .Returns(new[] { projectId });

        var useCase = new ListTasksUseCase(repository, membershipValidator);

        // Act
        var result = await useCase.ExecuteAsync(userId, new TaskFilterDto { Page = 2, PageSize = 10 }, CancellationToken.None);

        // Assert
        result.Total.Should().Be(25);
        result.Page.Should().Be(2);
        result.PageSize.Should().Be(10);
        result.Items.Should().HaveCount(10);
    }

    [Fact]
    public async Task Given_PageSizeAbove100_When_ListingTasks_Then_ClampsPageSizeTo100()
    {
        // Arrange
        var repository = Substitute.For<ITareaRepository>();
        var membershipValidator = Substitute.For<IProjectMembershipValidator>();
        var userId = Guid.NewGuid();
        var projectId = Guid.NewGuid();

        var tasks = Enumerable.Range(1, 5).Select(i => NewTask($"Task {i}", projectId, order: i)).AsQueryable();
        repository.Query().Returns(tasks);
        membershipValidator.GetAccessibleProjectIdsAsync(userId, Arg.Any<CancellationToken>())
            .Returns(new[] { projectId });

        var useCase = new ListTasksUseCase(repository, membershipValidator);

        // Act
        var result = await useCase.ExecuteAsync(userId, new TaskFilterDto { PageSize = 500 }, CancellationToken.None);

        // Assert
        result.PageSize.Should().Be(100);
    }

    private static ColumnTask NewTask(string title, Guid projectId, Guid? priorityId = null, decimal order = 1)
    {
        var columnId = Guid.NewGuid();
        var task = new ColumnTask(
            Guid.NewGuid(),
            title,
            "Description",
            priorityId ?? Guid.NewGuid(),
            Guid.NewGuid(),
            columnId,
            order,
            DateTimeOffset.UtcNow,
            null)
        {
            Column = new Column(columnId, "Column", 1, projectId, DateTimeOffset.UtcNow, null),
        };
        return task;
    }
}

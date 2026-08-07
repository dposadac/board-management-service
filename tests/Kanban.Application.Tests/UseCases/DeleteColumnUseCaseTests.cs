using Kanban.Application.UseCases;
using Kanban.Domain.Entities;
using Kanban.Domain.Exceptions;
using Kanban.Domain.Ports;
using Moq;
using Xunit;

namespace Kanban.Application.Tests.UseCases;

public class DeleteColumnUseCaseTests
{
    private readonly Mock<IColumnaRepository> _mockColumnRepository;
    private readonly Mock<ITareaRepository> _mockTaskRepository;
    private readonly DeleteColumnUseCase _useCase;

    public DeleteColumnUseCaseTests()
    {
        _mockColumnRepository = new Mock<IColumnaRepository>();
        _mockTaskRepository = new Mock<ITareaRepository>();
        _useCase = new DeleteColumnUseCase(_mockColumnRepository.Object, _mockTaskRepository.Object);
    }

    [Fact]
    public async Task Given_ColumnWithoutTasks_When_Deleting_Then_ReturnsTrue()
    {
        // Arrange
        var columnId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        var column = new Column(columnId, "To Delete", 1, projectId, DateTimeOffset.UtcNow, null);

        _mockColumnRepository
            .Setup(r => r.GetByIdAsync(columnId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(column);

        _mockTaskRepository
            .Setup(r => r.CountByColumnAsync(columnId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        _mockColumnRepository
            .Setup(r => r.DeleteAsync(columnId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _useCase.ExecuteAsync(columnId, CancellationToken.None);

        // Assert
        Assert.True(result);
        _mockColumnRepository.Verify(
            r => r.DeleteAsync(columnId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Given_ColumnWithTasks_When_Deleting_Then_ThrowsColumnaConTareasException()
    {
        // Arrange
        var columnId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        var column = new Column(columnId, "With Tasks", 1, projectId, DateTimeOffset.UtcNow, null);

        _mockColumnRepository
            .Setup(r => r.GetByIdAsync(columnId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(column);

        _mockTaskRepository
            .Setup(r => r.CountByColumnAsync(columnId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(5); // Column has 5 tasks

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ColumnaConTareasException>(
            async () => await _useCase.ExecuteAsync(columnId, CancellationToken.None));

        Assert.Contains("tareas", ex.Message.ToLower());
        _mockColumnRepository.Verify(
            r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Given_NonExistentColumnId_When_Deleting_Then_ReturnsFalse()
    {
        // Arrange
        var columnId = Guid.NewGuid();

        _mockColumnRepository
            .Setup(r => r.GetByIdAsync(columnId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Column?)null);

        // Act
        var result = await _useCase.ExecuteAsync(columnId, CancellationToken.None);

        // Assert
        Assert.False(result);
    }
}

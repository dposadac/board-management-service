using Kanban.Application.DTOs;
using Kanban.Application.UseCases;
using Kanban.Domain.Entities;
using Kanban.Domain.Ports;
using Moq;
using Xunit;

namespace Kanban.Application.Tests.UseCases;

public class UpdateColumnUseCaseTests
{
    private readonly Mock<IColumnaRepository> _mockRepository;
    private readonly UpdateColumnUseCase _useCase;

    public UpdateColumnUseCaseTests()
    {
        _mockRepository = new Mock<IColumnaRepository>();
        _useCase = new UpdateColumnUseCase(_mockRepository.Object);
    }

    [Fact]
    public async Task Given_ExistingColumn_When_Updating_Then_ReturnsUpdatedValues()
    {
        // Arrange
        var columnId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        var existingColumn = new Column(columnId, "Old Name", 1, projectId, DateTimeOffset.UtcNow, null);
        var request = new UpdateColumnRequest { Name = "New Name", Order = 2, ProjectId = projectId };

        _mockRepository
            .Setup(r => r.GetByIdAsync(columnId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingColumn);

        var updatedColumn = new Column(columnId, request.Name, (int)request.Order, projectId, existingColumn.CreatedAt, DateTimeOffset.UtcNow);
        _mockRepository
            .Setup(r => r.UpdateAsync(It.IsAny<Column>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(updatedColumn);

        // Act
        var result = await _useCase.ExecuteAsync(columnId, request, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New Name", result.Name);
        Assert.Equal(2, result.Order);
    }

    [Fact]
    public async Task Given_NonExistentColumnId_When_Updating_Then_ReturnsNull()
    {
        // Arrange
        var columnId = Guid.NewGuid();
        var request = new UpdateColumnRequest { Name = "Name", Order = 1, ProjectId = Guid.NewGuid() };

        _mockRepository
            .Setup(r => r.GetByIdAsync(columnId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Column?)null);

        // Act
        var result = await _useCase.ExecuteAsync(columnId, request, CancellationToken.None);

        // Assert
        Assert.Null(result);
    }
}

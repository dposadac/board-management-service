using Kanban.Application.DTOs;
using Kanban.Application.UseCases;
using Kanban.Domain.Entities;
using Kanban.Domain.Ports;
using Moq;

namespace Kanban.Application.Tests.UseCases;

public class CreateColumnUseCaseTests
{
    private readonly Mock<IColumnaRepository> _mockRepository;
    private readonly CreateColumnUseCase _useCase;

    public CreateColumnUseCaseTests()
    {
        _mockRepository = new Mock<IColumnaRepository>();
        _useCase = new CreateColumnUseCase(_mockRepository.Object);
    }

    [Fact]
    public async Task Given_ValidColumnData_When_Creating_Then_ReturnsColumnWithGeneratedId()
    {
        // Arrange
        var request = new CreateColumnRequest
        {
            Name = "Test Column",
            Order = 1,
            ProjectId = Guid.NewGuid(),
        };

        var createdColumn = new Column(
            Guid.NewGuid(),
            request.Name,
            (int)request.Order,
            request.ProjectId,
            DateTimeOffset.UtcNow,
            null);

        _mockRepository
            .Setup(r => r.CreateAsync(It.IsAny<Column>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdColumn);

        // Act
        var result = await _useCase.ExecuteAsync(request, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(request.Name, result.Name);
        Assert.Equal(request.Order, result.Order);
        Assert.Equal(request.ProjectId, result.ProjectId);
        _mockRepository.Verify(
            r => r.CreateAsync(It.IsAny<Column>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Given_EmptyName_When_Creating_Then_ThrowsArgumentException()
    {
        // Arrange
        var request = new CreateColumnRequest
        {
            Name = string.Empty,
            Order = 1,
            ProjectId = Guid.NewGuid(),
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ArgumentException>(
            async () => await _useCase.ExecuteAsync(request, CancellationToken.None));

        Assert.Contains("name", ex.Message.ToLower());
    }

    [Fact]
    public async Task Given_ValidData_When_CreatingMultipleTimes_Then_RepositoryCalledMultipleTimes()
    {
        // Arrange
        var request = new CreateColumnRequest
        {
            Name = "Column",
            Order = 1,
            ProjectId = Guid.NewGuid(),
        };

        var column = new Column(Guid.NewGuid(), request.Name, 1, request.ProjectId, DateTimeOffset.UtcNow, null);
        _mockRepository
            .Setup(r => r.CreateAsync(It.IsAny<Column>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(column);

        // Act
        await _useCase.ExecuteAsync(request, CancellationToken.None);
        await _useCase.ExecuteAsync(request, CancellationToken.None);

        // Assert
        _mockRepository.Verify(
            r => r.CreateAsync(It.IsAny<Column>(), It.IsAny<CancellationToken>()),
            Times.Exactly(2));
    }
}

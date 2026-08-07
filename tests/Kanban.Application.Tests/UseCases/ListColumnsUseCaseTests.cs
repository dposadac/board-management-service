using Kanban.Application.UseCases;
using Kanban.Domain.Entities;
using Kanban.Domain.Ports;
using Moq;
using Xunit;

namespace Kanban.Application.Tests.UseCases;

public class ListColumnsUseCaseTests
{
    private readonly Mock<IColumnaRepository> _mockRepository;
    private readonly ListColumnsUseCase _useCase;

    public ListColumnsUseCaseTests()
    {
        _mockRepository = new Mock<IColumnaRepository>();
        _useCase = new ListColumnsUseCase(_mockRepository.Object);
    }

    [Fact]
    public async Task Given_MultipleColumnsExist_When_Listing_Then_ReturnsPagedResults()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var columns = new List<Column>
        {
            new(Guid.NewGuid(), "Col1", 1, projectId, DateTimeOffset.UtcNow, null),
            new(Guid.NewGuid(), "Col2", 2, projectId, DateTimeOffset.UtcNow, null),
        };

        _mockRepository
            .Setup(r => r.ListAsync(null, null, 1, 20, It.IsAny<CancellationToken>()))
            .ReturnsAsync((2, columns));

        // Act
        var result = await _useCase.ExecuteAsync(null, null, 1, 20, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Total);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal(1, result.Page);
        Assert.Equal(20, result.PageSize);
    }

    [Fact]
    public async Task Given_FilterByProjectId_When_Listing_Then_RepositoryFiltersCalled()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var columns = new List<Column>
        {
            new(Guid.NewGuid(), "Col1", 1, projectId, DateTimeOffset.UtcNow, null),
        };

        _mockRepository
            .Setup(r => r.ListAsync(null, projectId, 1, 20, It.IsAny<CancellationToken>()))
            .ReturnsAsync((1, columns));

        // Act
        var result = await _useCase.ExecuteAsync(null, projectId, 1, 20, CancellationToken.None);

        // Assert
        Assert.Single(result.Items);
        _mockRepository.Verify(
            r => r.ListAsync(null, projectId, 1, 20, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Given_EmptyDatabase_When_Listing_Then_ReturnsEmptyList()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.ListAsync(null, null, 1, 20, It.IsAny<CancellationToken>()))
            .ReturnsAsync((0, new List<Column>()));

        // Act
        var result = await _useCase.ExecuteAsync(null, null, 1, 20, CancellationToken.None);

        // Assert
        Assert.Equal(0, result.Total);
        Assert.Empty(result.Items);
    }
}

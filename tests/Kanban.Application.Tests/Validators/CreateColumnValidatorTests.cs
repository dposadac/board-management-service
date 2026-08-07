using Kanban.Application.DTOs;
using Kanban.Application.Validators;
using Kanban.Domain.Ports;
using Moq;
using Xunit;

namespace Kanban.Application.Tests.Validators;

public class CreateColumnValidatorTests
{
    private readonly Mock<IProyectoRepository> _mockProjectRepository;
    private readonly CreateColumnValidator _validator;

    public CreateColumnValidatorTests()
    {
        _mockProjectRepository = new Mock<IProyectoRepository>();
        _validator = new CreateColumnValidator(_mockProjectRepository.Object);
    }

    [Fact]
    public async Task Given_ValidData_When_Validating_Then_ReturnsNoErrors()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var request = new CreateColumnRequest
        {
            Name = "Valid Column",
            Order = 1,
            ProjectId = projectId,
        };

        _mockProjectRepository
            .Setup(r => r.ExistsAsync(projectId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _validator.ValidateAsync(request, CancellationToken.None);

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task Given_EmptyName_When_Validating_Then_ReturnsError()
    {
        // Arrange
        var request = new CreateColumnRequest
        {
            Name = string.Empty,
            Order = 1,
            ProjectId = Guid.NewGuid(),
        };

        // Act
        var result = await _validator.ValidateAsync(request, CancellationToken.None);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Name");
    }

    [Fact]
    public async Task Given_NameExceeds100Chars_When_Validating_Then_ReturnsError()
    {
        // Arrange
        var request = new CreateColumnRequest
        {
            Name = new string('a', 101),
            Order = 1,
            ProjectId = Guid.NewGuid(),
        };

        // Act
        var result = await _validator.ValidateAsync(request, CancellationToken.None);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Name");
    }

    [Fact]
    public async Task Given_NonExistentProjectId_When_Validating_Then_ReturnsError()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var request = new CreateColumnRequest
        {
            Name = "Valid Name",
            Order = 1,
            ProjectId = projectId,
        };

        _mockProjectRepository
            .Setup(r => r.ExistsAsync(projectId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _validator.ValidateAsync(request, CancellationToken.None);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "ProjectId");
    }

    [Fact]
    public async Task Given_WhitespaceOnlyName_When_Validating_Then_ReturnsError()
    {
        // Arrange
        var request = new CreateColumnRequest
        {
            Name = "   ",
            Order = 1,
            ProjectId = Guid.NewGuid(),
        };

        // Act
        var result = await _validator.ValidateAsync(request, CancellationToken.None);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Name");
    }
}

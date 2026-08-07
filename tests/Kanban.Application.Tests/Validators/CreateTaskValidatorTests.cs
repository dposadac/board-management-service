using FluentAssertions;
using FluentValidation;
using Kanban.Application.DTOs;
using Kanban.Application.Validators;
using Kanban.Domain.Ports;
using NSubstitute;
using Xunit;

namespace Kanban.Application.Tests.Validators;

/// <summary>
/// Tests para CreateTaskValidator (validaciones de formato y referencias).
/// Formato Gherkin en inglés + bloques AAA.
/// </summary>
public class CreateTaskValidatorTests
{
    [Fact]
    public async Task Given_ValidData_When_CreatingTask_Then_PassesValidation()
    {
        // Arrange
        var validator = CreateValidator();
        var dto = ValidDto();

        // Act
        var result = await validator.ValidateAsync(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Given_EmptyTitle_When_CreatingTask_Then_Returns400ValidationError()
    {
        // Arrange
        var validator = CreateValidator();
        var dto = ValidDto();
        dto.Title = string.Empty;

        // Act
        var result = await validator.ValidateAsync(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Title" && e.ErrorMessage.Contains("obligatorio"));
    }

    [Fact]
    public async Task Given_TitleTooLong_When_CreatingTask_Then_Returns400ValidationError()
    {
        // Arrange
        var validator = CreateValidator();
        var dto = ValidDto();
        dto.Title = new string('a', 201);

        // Act
        var result = await validator.ValidateAsync(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Title" && e.ErrorMessage.Contains("200"));
    }

    [Fact]
    public async Task Given_EmptyDescription_When_CreatingTask_Then_Returns400ValidationError()
    {
        // Arrange
        var validator = CreateValidator();
        var dto = ValidDto();
        dto.Description = string.Empty;

        // Act
        var result = await validator.ValidateAsync(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Description" && e.ErrorMessage.Contains("obligatoria"));
    }

    [Fact]
    public async Task Given_DescriptionTooLong_When_CreatingTask_Then_Returns400ValidationError()
    {
        // Arrange
        var validator = CreateValidator();
        var dto = ValidDto();
        dto.Description = new string('a', 2001);

        // Act
        var result = await validator.ValidateAsync(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Description" && e.ErrorMessage.Contains("2000"));
    }

    [Fact]
    public async Task Given_NonexistentPriorityId_When_CreatingTask_Then_Returns400ValidationError()
    {
        // Arrange
        var validator = CreateValidator(priorityExists: false);
        var dto = ValidDto();

        // Act
        var result = await validator.ValidateAsync(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "PriorityId" && e.ErrorMessage.Contains("prioridad"));
    }

    [Fact]
    public async Task Given_NonexistentAssigneeId_When_CreatingTask_Then_Returns400ValidationError()
    {
        // Arrange
        var validator = CreateValidator(userExists: false);
        var dto = ValidDto();

        // Act
        var result = await validator.ValidateAsync(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "AssigneeId" && e.ErrorMessage.Contains("responsable"));
    }

    [Fact]
    public async Task Given_NonexistentColumnId_When_CreatingTask_Then_Returns400ValidationError()
    {
        // Arrange
        var validator = CreateValidator(columnExists: false);
        var dto = ValidDto();

        // Act
        var result = await validator.ValidateAsync(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ColumnId" && e.ErrorMessage.Contains("columna"));
    }

    private static CreateTaskDto ValidDto() => new()
    {
        Title = "Valid title",
        Description = "Valid description",
        PriorityId = Guid.NewGuid(),
        AssigneeId = Guid.NewGuid(),
        ColumnId = Guid.NewGuid(),
        Order = 1.0m,
    };

    private static CreateTaskValidator CreateValidator(bool priorityExists = true, bool userExists = true, bool columnExists = true)
    {
        var prioridadRepo = Substitute.For<IPrioridadRepository>();
        var userRepo = Substitute.For<IUserRepository>();
        var columnaRepo = Substitute.For<IColumnaRepository>();

        prioridadRepo.ExistsAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns(priorityExists);
        userRepo.ExistsAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns(userExists);
        columnaRepo.ExistsAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns(columnExists);

        return new CreateTaskValidator(prioridadRepo, userRepo, columnaRepo);
    }
}

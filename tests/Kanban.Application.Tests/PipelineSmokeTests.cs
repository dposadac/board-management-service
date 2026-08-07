namespace Kanban.Application.Tests;

/// <summary>
/// Confirma que el pipeline de pruebas de la capa de aplicacion esta operativo (FR-006).
/// </summary>
public sealed class PipelineSmokeTests
{
    [Fact]
    public void Given_TestPipelineIsConfigured_When_RunningApplicationSuite_Then_ExecutesSuccessfully()
    {
        // Arrange
        var pipelineIsConfigured = true;

        // Act
        var executed = pipelineIsConfigured;

        // Assert
        Assert.True(executed);
    }
}

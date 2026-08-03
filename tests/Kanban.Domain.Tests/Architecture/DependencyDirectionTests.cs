using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using Kanban.Domain.Entities;

namespace Kanban.Domain.Tests.Architecture;

/// <summary>
/// Guarda arquitectonica del Principio I: convierte la direccion de referencias en una
/// verificacion automatizada en vez de una revision manual (SC-008).
/// </summary>
public sealed class DependencyDirectionTests
{
    private static readonly string[] ForbiddenAssemblyPrefixes =
    [
        "Microsoft.EntityFrameworkCore",
        "Microsoft.AspNetCore",
        "Npgsql",
        "Swashbuckle",
    ];

    [Fact]
    public void Given_DomainAssembly_When_InspectingReferences_Then_ContainsNoInfrastructurePackages()
    {
        // Arrange
        var domainAssembly = typeof(User).Assembly;

        // Act
        var forbidden = FindForbiddenReferences(domainAssembly);

        // Assert
        Assert.True(
            forbidden.Length == 0,
            $"Kanban.Domain no debe referenciar infraestructura. Encontrado: {string.Join(", ", forbidden)}");
    }

    [Fact]
    public void Given_ApplicationAssembly_When_InspectingReferences_Then_ContainsNoInfrastructurePackages()
    {
        // Arrange
        var applicationAssembly = typeof(Kanban.Application.UseCases.LoginUseCase).Assembly;

        // Act
        var forbidden = FindForbiddenReferences(applicationAssembly);

        // Assert
        Assert.True(
            forbidden.Length == 0,
            $"Kanban.Application no debe referenciar infraestructura. Encontrado: {string.Join(", ", forbidden)}");
    }

    [Fact]
    public void Given_DomainAssembly_When_InspectingReferences_Then_DoesNotDependOnApplication()
    {
        // Arrange
        var domainAssembly = typeof(User).Assembly;

        // Act
        var referencesApplication = domainAssembly
            .GetReferencedAssemblies()
            .Any(reference => reference.Name == "Kanban.Application");

        // Assert
        Assert.False(referencesApplication, "La direccion de referencias es Application -> Domain, nunca al reves.");
    }

    [Fact]
    public void Given_DomainProjectFile_When_InspectingPackageReferences_Then_DeclaresNone()
    {
        // Arrange
        // La inspeccion de ensamblados detecta uso efectivo, no declaracion: el compilador
        // elimina de los metadatos las referencias que no se usan. Sin esta prueba, alguien
        // podria añadir un PackageReference a Domain y la suite seguiria en verde hasta que
        // alguien lo usara, momento en el que la violacion ya estaria normalizada.
        var projectFile = LocateDomainProjectFile();
        var project = XDocument.Load(projectFile);

        // Act
        var declaredPackages = project
            .Descendants("PackageReference")
            .Select(element => element.Attribute("Include")?.Value ?? string.Empty)
            .ToArray();

        // Assert
        Assert.True(
            declaredPackages.Length == 0,
            $"Kanban.Domain no debe declarar ningun paquete. Declarados: {string.Join(", ", declaredPackages)}");
    }

    private static string LocateDomainProjectFile()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "global.json")))
        {
            directory = directory.Parent;
        }

        Assert.NotNull(directory);

        var projectFile = Path.Combine(directory!.FullName, "src", "Kanban.Domain", "Kanban.Domain.csproj");
        Assert.True(File.Exists(projectFile), $"No se encontro el proyecto de dominio en {projectFile}.");

        return projectFile;
    }

    private static string[] FindForbiddenReferences(Assembly assembly) =>
        assembly
            .GetReferencedAssemblies()
            .Select(reference => reference.Name ?? string.Empty)
            .Where(name => ForbiddenAssemblyPrefixes.Any(prefix =>
                name.StartsWith(prefix, System.StringComparison.Ordinal)))
            .ToArray();
}

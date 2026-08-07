using FluentValidation;
using Kanban.Application.DTOs;
using Kanban.Domain.Ports;

namespace Kanban.Application.Validators;

public class CreateColumnValidator : AbstractValidator<CreateColumnRequest>
{
    private readonly IProyectoRepository _proyectoRepository;

    public CreateColumnValidator(IProyectoRepository proyectoRepository)
    {
        _proyectoRepository = proyectoRepository;

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("El nombre es obligatorio.")
            .Length(1, 100)
            .WithMessage("El nombre debe tener entre 1 y 100 caracteres.")
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("El nombre no puede contener solo espacios en blanco.");

        RuleFor(x => x.Order)
            .NotNull()
            .WithMessage("El orden es obligatorio.");

        RuleFor(x => x.ProjectId)
            .MustAsync(async (projectId, ct) =>
            {
                return await _proyectoRepository.ExistsAsync(projectId, ct);
            })
            .WithMessage("El id proyecto enviado no es válido.");
    }
}

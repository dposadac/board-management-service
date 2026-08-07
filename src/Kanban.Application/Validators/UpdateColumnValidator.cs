using FluentValidation;
using Kanban.Application.DTOs;
using Kanban.Domain.Ports;

namespace Kanban.Application.Validators;

public class UpdateColumnValidator : AbstractValidator<UpdateColumnRequest>
{
    public UpdateColumnValidator(IProyectoRepository proyectoRepository)
    {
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
            .NotEmpty()
            .WithMessage("El proyecto es obligatorio.")
            .MustAsync(async (projectId, ct) => await proyectoRepository.ExistsAsync(projectId, ct))
            .WithMessage("El proyecto especificado no es válido.");
    }
}

using FluentValidation;
using Kanban.Application.DTOs;
using Kanban.Domain.Ports;

namespace Kanban.Application.Validators;

/// <summary>
/// Validador para CreateTaskDto.
/// Ejecuta validaciones de formato (longitud, obligatoriedad) y referencias (BD).
/// Obligatorio en Controller antes de invocar CreateTaskUseCase (Principio II TDD).
/// </summary>
public class CreateTaskValidator : AbstractValidator<CreateTaskDto>
{
    private readonly IPrioridadRepository _prioridadRepo;
    private readonly IUserRepository _usuarioRepo;
    private readonly IColumnaRepository _columnaRepo;

    public CreateTaskValidator(
        IPrioridadRepository prioridadRepo,
        IUserRepository usuarioRepo,
        IColumnaRepository columnaRepo)
    {
        _prioridadRepo = prioridadRepo;
        _usuarioRepo = usuarioRepo;
        _columnaRepo = columnaRepo;

        // Validaciones de formato (rápidas, sincrónicas)
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("El título es obligatorio.")
            .MaximumLength(200).WithMessage("El título no puede exceder 200 caracteres.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("La descripción es obligatoria.")
            .MaximumLength(2000).WithMessage("La descripción no puede exceder 2000 caracteres.");

        RuleFor(x => x.Order)
            .GreaterThanOrEqualTo(0).WithMessage("El orden debe ser un número válido.");

        // Validaciones de referencias (asincrónicas, consultan BD)
        RuleFor(x => x.PriorityId)
            .MustAsync(async (priorityId, ct) =>
            {
                return await _prioridadRepo.ExistsAsync(priorityId, ct);
            })
            .WithMessage("La prioridad enviada no es válida.");

        RuleFor(x => x.AssigneeId)
            .MustAsync(async (assigneeId, ct) =>
            {
                return await _usuarioRepo.ExistsAsync(assigneeId, ct);
            })
            .WithMessage("El responsable enviado no es válido.");

        RuleFor(x => x.ColumnId)
            .MustAsync(async (columnId, ct) =>
            {
                return await _columnaRepo.ExistsAsync(columnId, ct);
            })
            .WithMessage("La columna enviada no es válida.");
    }
}

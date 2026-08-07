using Kanban.Domain.Exceptions;
using Kanban.Domain.Ports;

namespace Kanban.Application.UseCases;

public class DeleteColumnUseCase
{
    private readonly IColumnaRepository _columnRepository;
    private readonly ITareaRepository _taskRepository;

    public DeleteColumnUseCase(IColumnaRepository columnRepository, ITareaRepository taskRepository)
    {
        _columnRepository = columnRepository;
        _taskRepository = taskRepository;
    }

    public async Task<bool> ExecuteAsync(Guid id, CancellationToken cancellationToken)
    {
        var existing = await _columnRepository.GetByIdAsync(id, cancellationToken);
        if (existing == null)
        {
            return false;
        }

        // Validar que la columna no contenga tareas (regla de negocio)
        var taskCount = await _taskRepository.CountByColumnAsync(id, cancellationToken);
        if (taskCount > 0)
        {
            throw new ColumnaConTareasException();
        }

        return await _columnRepository.DeleteAsync(id, cancellationToken);
    }
}

namespace Kanban.Domain.Exceptions;

public class ColumnaConTareasException : DomainException
{
    public ColumnaConTareasException()
        : base("No se puede eliminar una columna que contiene tareas.")
    {
    }
}

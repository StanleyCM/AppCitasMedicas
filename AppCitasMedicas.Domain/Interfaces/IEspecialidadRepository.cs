using AppCitasMedicas.Domain.Entities;

namespace AppCitasMedicas.Domain.Interfaces;

public interface IEspecialidadRepository
{
    void Agregar(Especialidad especialidad);
    Especialidad? ObtenerPorId(Guid id);
    IReadOnlyList<Especialidad> ObtenerTodos();
}

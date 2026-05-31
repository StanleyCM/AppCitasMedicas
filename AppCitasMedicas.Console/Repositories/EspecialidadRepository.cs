using AppCitasMedicas.Domain.Entities;
using AppCitasMedicas.Domain.Interfaces;

namespace AppCitasMedicas.Console.Repositories;

public class EspecialidadRepository : IEspecialidadRepository
{
    private readonly List<Especialidad> _especialidades = [];

    public void Agregar(Especialidad especialidad)
    {
        _especialidades.Add(especialidad);
    }

    public Especialidad? ObtenerPorId(Guid id)
    {
        return _especialidades.FirstOrDefault(especialidad => especialidad.Id == id);
    }

    public IReadOnlyList<Especialidad> ObtenerTodos()
    {
        return _especialidades;
    }
}

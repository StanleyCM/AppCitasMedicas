using AppCitasMedicas.Domain.Entities;
using AppCitasMedicas.Domain.Interfaces;

namespace AppCitasMedicas.Console.Repositories;

public class PacienteRepository : IPacienteRepository
{
    private readonly List<Paciente> _pacientes = [];

    public void Agregar(Paciente paciente)
    {
        _pacientes.Add(paciente);
    }

    public Paciente? ObtenerPorId(Guid id)
    {
        return _pacientes.FirstOrDefault(paciente => paciente.Id == id);
    }

    public IReadOnlyList<Paciente> ObtenerTodos()
    {
        return _pacientes;
    }
}

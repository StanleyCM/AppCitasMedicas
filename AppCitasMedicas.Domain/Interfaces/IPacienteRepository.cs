using AppCitasMedicas.Domain.Entities;

namespace AppCitasMedicas.Domain.Interfaces;

public interface IPacienteRepository
{
    void Agregar(Paciente paciente);
    Paciente? ObtenerPorId(Guid id);
    IReadOnlyList<Paciente> ObtenerTodos();
}

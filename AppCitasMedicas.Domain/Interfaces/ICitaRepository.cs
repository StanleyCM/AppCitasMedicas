using AppCitasMedicas.Domain.Entities;

namespace AppCitasMedicas.Domain.Interfaces;

// ISP: este contrato contiene solo operaciones relacionadas con citas.
// DIP/LSP: los servicios dependen de esta abstraccion y pueden usar cualquier implementacion compatible.
public interface ICitaRepository
{
    void Agregar(Cita cita);
    Cita? ObtenerPorId(Guid id);
    IReadOnlyList<Cita> ObtenerTodas();
    IReadOnlyList<Cita> ObtenerPorPaciente(Guid pacienteId);
    IReadOnlyList<Cita> ObtenerPorMedico(Guid medicoId);
    bool MedicoTieneCita(Guid medicoId, DateTime fechaHora, Guid? citaExcluidaId = null);
}

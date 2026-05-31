using AppCitasMedicas.Domain.Entities;
using AppCitasMedicas.Domain.Interfaces;

namespace AppCitasMedicas.Console.Repositories;

// KISS/YAGNI: repositorio en memoria con List<T>, sin base de datos ni frameworks externos.
// LSP: puede reemplazarse por otra implementacion de ICitaRepository sin romper CitaService.
public class CitaRepository : ICitaRepository
{
    private readonly List<Cita> _citas = [];

    public void Agregar(Cita cita)
    {
        _citas.Add(cita);
    }

    public Cita? ObtenerPorId(Guid id)
    {
        return _citas.FirstOrDefault(cita => cita.Id == id);
    }

    public IReadOnlyList<Cita> ObtenerTodas()
    {
        return _citas;
    }

    public IReadOnlyList<Cita> ObtenerPorPaciente(Guid pacienteId)
    {
        return _citas
            .Where(cita => cita.Paciente.Id == pacienteId)
            .OrderBy(cita => cita.FechaHora)
            .ToList();
    }

    public IReadOnlyList<Cita> ObtenerPorMedico(Guid medicoId)
    {
        return _citas
            .Where(cita => cita.Medico.Id == medicoId)
            .OrderBy(cita => cita.FechaHora)
            .ToList();
    }

    public bool MedicoTieneCita(Guid medicoId, DateTime fechaHora, Guid? citaExcluidaId = null)
    {
        return _citas.Any(cita =>
            cita.Medico.Id == medicoId
            && cita.Id != citaExcluidaId
            && cita.EstaActiva()
            && cita.FechaHora == fechaHora);
    }
}

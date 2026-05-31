using AppCitasMedicas.Domain.Entities;
using AppCitasMedicas.Domain.Interfaces;
using AppCitasMedicas.Domain.Shared;

namespace AppCitasMedicas.Application.Services;

// SRP/SoC: coordina los casos de uso de citas sin leer ni escribir en consola.
// DIP: trabaja con repositorios por interfaz, no con clases concretas de infraestructura.
public class CitaService
{
    private readonly ICitaRepository _citaRepository;
    private readonly IPacienteRepository _pacienteRepository;
    private readonly IMedicoRepository _medicoRepository;
    private readonly NotificacionService _notificacionService;

    public CitaService(
        ICitaRepository citaRepository,
        IPacienteRepository pacienteRepository,
        IMedicoRepository medicoRepository,
        NotificacionService notificacionService)
    {
        _citaRepository = citaRepository;
        _pacienteRepository = pacienteRepository;
        _medicoRepository = medicoRepository;
        _notificacionService = notificacionService;
    }

    public Cita Agendar(Guid pacienteId, Guid medicoId, DateTime fechaHora, string motivo)
    {
        // DRY: reutiliza Validador en lugar de repetir reglas de fecha y campos obligatorios.
        Validador.ValidarFechaFutura(fechaHora, "Fecha y hora");
        Validador.ValidarTextoObligatorio(motivo, "Motivo");

        var paciente = ObtenerPaciente(pacienteId);
        var medico = ObtenerMedico(medicoId);
        ValidarDisponibilidad(medico.Id, fechaHora);

        var cita = new Cita(paciente, medico, fechaHora, motivo.Trim());
        _citaRepository.Agregar(cita);
        return cita;
    }

    public IReadOnlyList<Cita> ConsultarPorPaciente(Guid pacienteId)
    {
        _ = ObtenerPaciente(pacienteId);
        return _citaRepository.ObtenerPorPaciente(pacienteId);
    }

    public IReadOnlyList<Cita> ConsultarPorMedico(Guid medicoId)
    {
        _ = ObtenerMedico(medicoId);
        return _citaRepository.ObtenerPorMedico(medicoId);
    }

    public void Cancelar(Guid citaId)
    {
        var cita = ObtenerPorId(citaId);

        if (!cita.EstaActiva())
        {
            throw new InvalidOperationException("Solo se pueden cancelar citas programadas.");
        }

        cita.Cancelar();
    }

    public void Reprogramar(Guid citaId, DateTime nuevaFecha)
    {
        Validador.ValidarFechaFutura(nuevaFecha, "Nueva fecha");

        var cita = ObtenerPorId(citaId);

        if (!cita.EstaActiva())
        {
            throw new InvalidOperationException("Solo se pueden reprogramar citas programadas.");
        }

        ValidarDisponibilidad(cita.Medico.Id, nuevaFecha, cita.Id);
        cita.Reprogramar(nuevaFecha);
    }

    public IReadOnlyList<Cita> ObtenerTodas()
    {
        return _citaRepository.ObtenerTodas();
    }

    public IReadOnlyList<Cita> ObtenerProximas(DateTime desde, DateTime hasta)
    {
        return _citaRepository.ObtenerTodas()
            .Where(cita => cita.EstaActiva() && cita.FechaHora >= desde && cita.FechaHora <= hasta)
            .OrderBy(cita => cita.FechaHora)
            .ToList();
    }

    public int EnviarRecordatorios(DateTime desde, DateTime hasta)
    {
        var citas = ObtenerProximas(desde, hasta);

        foreach (var cita in citas)
        {
            // OCP: CitaService no sabe si el recordatorio sale por consola, SMS o correo.
            _notificacionService.EnviarRecordatorio(cita);
        }

        return citas.Count;
    }

    private Cita ObtenerPorId(Guid citaId)
    {
        return _citaRepository.ObtenerPorId(citaId)
            ?? throw new InvalidOperationException("La cita indicada no existe.");
    }

    private Paciente ObtenerPaciente(Guid pacienteId)
    {
        return _pacienteRepository.ObtenerPorId(pacienteId)
            ?? throw new InvalidOperationException("El paciente indicado no existe.");
    }

    private Medico ObtenerMedico(Guid medicoId)
    {
        return _medicoRepository.ObtenerPorId(medicoId)
            ?? throw new InvalidOperationException("El medico indicado no existe.");
    }

    private void ValidarDisponibilidad(Guid medicoId, DateTime fechaHora, Guid? citaExcluidaId = null)
    {
        // SRP: la regla de disponibilidad se mantiene en Application, no en los menus.
        if (_citaRepository.MedicoTieneCita(medicoId, fechaHora, citaExcluidaId))
        {
            throw new InvalidOperationException("El medico ya tiene una cita programada en esa fecha y hora.");
        }
    }
}

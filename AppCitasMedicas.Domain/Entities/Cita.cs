using AppCitasMedicas.Domain.Enums;

namespace AppCitasMedicas.Domain.Entities;

// SRP: la entidad Cita solo representa una cita y sus cambios de estado.
// SoC: no imprime en consola ni conoce repositorios, servicios o menus.
public class Cita
{
    public Cita(Paciente paciente, Medico medico, DateTime fechaHora, string motivo)
    {
        Id = Guid.NewGuid();
        Paciente = paciente;
        Medico = medico;
        FechaHora = fechaHora;
        Motivo = motivo;
        Estado = EstadoCita.PROGRAMADA;
    }

    public Guid Id { get; }
    public Paciente Paciente { get; private set; }
    public Medico Medico { get; private set; }
    public DateTime FechaHora { get; private set; }
    public EstadoCita Estado { get; private set; }
    public string Motivo { get; private set; }

    public void Cancelar()
    {
        Estado = EstadoCita.CANCELADA;
    }

    public void Reprogramar(DateTime nuevaFecha)
    {
        FechaHora = nuevaFecha;
    }

    public bool EstaActiva()
    {
        return Estado == EstadoCita.PROGRAMADA;
    }
}

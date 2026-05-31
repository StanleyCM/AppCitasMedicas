using AppCitasMedicas.Domain.Entities;
using AppCitasMedicas.Domain.Interfaces;

namespace AppCitasMedicas.Console.Notifications;

public class ConsoleNotificador : INotificador
{
    public void EnviarRecordatorio(Cita cita)
    {
        System.Console.WriteLine(
            $"Recordatorio: {cita.Paciente.Nombre} tiene cita con {cita.Medico.Nombre} el {cita.FechaHora:dd/MM/yyyy HH:mm}.");
    }
}

using AppCitasMedicas.Domain.Entities;

namespace AppCitasMedicas.Domain.Interfaces;

// ISP: la interfaz expone solo la operacion necesaria para notificar.
// OCP/LSP: se pueden agregar ConsoleNotificador, SmsNotificador o EmailNotificador sin cambiar los servicios.
public interface INotificador
{
    void EnviarRecordatorio(Cita cita);
}

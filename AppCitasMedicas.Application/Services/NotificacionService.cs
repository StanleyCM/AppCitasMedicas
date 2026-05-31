using AppCitasMedicas.Domain.Entities;
using AppCitasMedicas.Domain.Interfaces;

namespace AppCitasMedicas.Application.Services;

// OCP/DIP: el servicio depende de INotificador, por eso se puede cambiar el canal sin tocar la logica.
public class NotificacionService
{
    private readonly INotificador _notificador;

    public NotificacionService(INotificador notificador)
    {
        _notificador = notificador;
    }

    public void EnviarRecordatorio(Cita cita)
    {
        _notificador.EnviarRecordatorio(cita);
    }
}

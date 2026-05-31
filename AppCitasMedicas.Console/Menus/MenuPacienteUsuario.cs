using AppCitasMedicas.Application.Services;
using AppCitasMedicas.Domain.Entities;

namespace AppCitasMedicas.Console.Menus;

public class MenuPacienteUsuario
{
    private readonly MedicoService _medicoService;
    private readonly CitaService _citaService;
    private readonly Paciente _paciente;

    public MenuPacienteUsuario(MedicoService medicoService, CitaService citaService, Paciente paciente)
    {
        _medicoService = medicoService;
        _citaService = citaService;
        _paciente = paciente;
    }

    public void Iniciar()
    {
        string? opcion;

        do
        {
            LimpiarPantalla();
            System.Console.WriteLine($"=== MENU PACIENTE: {_paciente.Nombre} ===");
            System.Console.WriteLine("1. Agendar cita");
            System.Console.WriteLine("2. Consultar mis citas");
            System.Console.WriteLine("3. Cancelar cita");
            System.Console.WriteLine("4. Reprogramar cita");
            System.Console.WriteLine("0. Volver");
            System.Console.Write("Seleccione una opcion: ");
            opcion = System.Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Agendar();
                    break;
                case "2":
                    ConsultarMisCitas();
                    break;
                case "3":
                    Cancelar();
                    break;
                case "4":
                    Reprogramar();
                    break;
                case "0":
                    break;
                default:
                    MostrarMensaje("Opcion no valida.");
                    break;
            }
        }
        while (opcion != "0");
    }

    private void Agendar()
    {
        try
        {
            var medicoId = MenuMedicos.SeleccionarMedico(_medicoService.ObtenerTodos());
            var fechaHora = MenuCitas.LeerFechaCita("Fecha y hora (dd/MM/yy HH:mm): ");
            System.Console.Write("Motivo: ");
            var motivo = System.Console.ReadLine() ?? string.Empty;

            var cita = _citaService.Agendar(_paciente.Id, medicoId, fechaHora, motivo);
            MostrarMensaje($"Cita agendada para {cita.FechaHora:dd/MM/yy HH:mm}.");
        }
        catch (Exception ex)
        {
            MostrarMensaje(ex.Message);
        }
    }

    private void ConsultarMisCitas()
    {
        try
        {
            MenuCitas.MostrarCitas(_citaService.ConsultarPorPaciente(_paciente.Id));
            Pausar();
        }
        catch (Exception ex)
        {
            MostrarMensaje(ex.Message);
        }
    }

    private void Cancelar()
    {
        try
        {
            var citaId = MenuCitas.SeleccionarCita(_citaService.ConsultarPorPaciente(_paciente.Id));
            _citaService.Cancelar(citaId);
            MostrarMensaje("Cita cancelada correctamente.");
        }
        catch (Exception ex)
        {
            MostrarMensaje(ex.Message);
        }
    }

    private void Reprogramar()
    {
        try
        {
            var citaId = MenuCitas.SeleccionarCita(_citaService.ConsultarPorPaciente(_paciente.Id));
            var nuevaFecha = MenuCitas.LeerFechaCita("Nueva fecha y hora (dd/MM/yy HH:mm): ");
            _citaService.Reprogramar(citaId, nuevaFecha);
            MostrarMensaje("Cita reprogramada correctamente.");
        }
        catch (Exception ex)
        {
            MostrarMensaje(ex.Message);
        }
    }

    private static void MostrarMensaje(string mensaje)
    {
        System.Console.WriteLine();
        System.Console.WriteLine(mensaje);
        Pausar();
    }

    private static void Pausar()
    {
        System.Console.WriteLine("Presione ENTER para continuar.");
        System.Console.ReadLine();
    }

    private static void LimpiarPantalla()
    {
        try
        {
            System.Console.Clear();
        }
        catch (IOException)
        {
        }
    }
}

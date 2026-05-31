using AppCitasMedicas.Application.Services;
using AppCitasMedicas.Domain.Entities;
using System.Globalization;

namespace AppCitasMedicas.Console.Menus;

// SoC: el menu solo maneja entrada/salida y delega la logica de negocio a los servicios.
public class MenuCitas
{
    private readonly CitaService _citaService;
    private readonly PacienteService _pacienteService;
    private readonly MedicoService _medicoService;

    public MenuCitas(CitaService citaService, PacienteService pacienteService, MedicoService medicoService)
    {
        _citaService = citaService;
        _pacienteService = pacienteService;
        _medicoService = medicoService;
    }

    public void Iniciar()
    {
        string? opcion;

        do
        {
            LimpiarPantalla();
            System.Console.WriteLine("=== CITAS ===");
            System.Console.WriteLine("1. Agendar cita");
            System.Console.WriteLine("2. Consultar citas por paciente");
            System.Console.WriteLine("3. Consultar citas por medico");
            System.Console.WriteLine("4. Cancelar cita");
            System.Console.WriteLine("5. Reprogramar cita");
            System.Console.WriteLine("0. Volver");
            System.Console.Write("Seleccione una opcion: ");
            opcion = System.Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Agendar();
                    break;
                case "2":
                    ConsultarPorPaciente();
                    break;
                case "3":
                    ConsultarPorMedico();
                    break;
                case "4":
                    Cancelar();
                    break;
                case "5":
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
            var pacienteId = SeleccionarPaciente(_pacienteService.ObtenerTodos());
            var medicoId = MenuMedicos.SeleccionarMedico(_medicoService.ObtenerTodos());
            var fechaHora = LeerFechaCita("Fecha y hora (dd/MM/yy HH:mm): ");
            System.Console.Write("Motivo: ");
            var motivo = System.Console.ReadLine() ?? string.Empty;

            var cita = _citaService.Agendar(pacienteId, medicoId, fechaHora, motivo);
            MostrarMensaje($"Cita agendada para {cita.FechaHora:dd/MM/yy HH:mm}.");
        }
        catch (Exception ex)
        {
            MostrarMensaje(ex.Message);
        }
    }

    private void ConsultarPorPaciente()
    {
        try
        {
            var pacienteId = SeleccionarPaciente(_pacienteService.ObtenerTodos());
            MostrarCitas(_citaService.ConsultarPorPaciente(pacienteId));
            Pausar();
        }
        catch (Exception ex)
        {
            MostrarMensaje(ex.Message);
        }
    }

    private void ConsultarPorMedico()
    {
        try
        {
            var medicoId = MenuMedicos.SeleccionarMedico(_medicoService.ObtenerTodos());
            MostrarCitas(_citaService.ConsultarPorMedico(medicoId));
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
            var citaId = SeleccionarCita(_citaService.ObtenerTodas());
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
            var citaId = SeleccionarCita(_citaService.ObtenerTodas());
            var nuevaFecha = LeerFechaCita("Nueva fecha y hora (dd/MM/yy HH:mm): ");
            _citaService.Reprogramar(citaId, nuevaFecha);
            MostrarMensaje("Cita reprogramada correctamente.");
        }
        catch (Exception ex)
        {
            MostrarMensaje(ex.Message);
        }
    }

    internal static Guid SeleccionarPaciente(IReadOnlyList<Paciente> pacientes)
    {
        if (pacientes.Count == 0)
        {
            throw new InvalidOperationException("No hay pacientes registrados.");
        }

        MenuPacientes.MostrarPacientes(pacientes);
        var indice = LeerIndice("Seleccione un paciente: ", pacientes.Count);
        return pacientes[indice].Id;
    }

    internal static Guid SeleccionarCita(IReadOnlyList<Cita> citas)
    {
        if (citas.Count == 0)
        {
            throw new InvalidOperationException("No hay citas registradas.");
        }

        MostrarCitas(citas);
        var indice = LeerIndice("Seleccione una cita: ", citas.Count);
        return citas[indice].Id;
    }

    internal static void MostrarCitas(IReadOnlyList<Cita> citas)
    {
        System.Console.WriteLine();

        if (citas.Count == 0)
        {
            System.Console.WriteLine("No hay citas registradas.");
            return;
        }

        for (var i = 0; i < citas.Count; i++)
        {
            var cita = citas[i];
            System.Console.WriteLine(
                $"{i + 1}. {cita.FechaHora:dd/MM/yy HH:mm} | {cita.Paciente.Nombre} | {cita.Medico.Nombre} | {cita.Estado} | {cita.Motivo}");
        }
    }

    internal static DateTime LeerFechaCita(string etiqueta)
    {
        System.Console.Write(etiqueta);
        var valor = System.Console.ReadLine()?.Trim();

        if (!DateTime.TryParseExact(
                valor,
                ["dd/MM/yy HH:mm", "dd/MM/yyyy HH:mm"],
                CultureInfo.InvariantCulture,
                DateTimeStyles.AllowWhiteSpaces,
                out var fecha))
        {
            throw new ArgumentException("La fecha ingresada no tiene un formato valido. Use dd/MM/yy HH:mm. Ejemplo: 31/12/26 10:00.");
        }

        return fecha;
    }

    private static int LeerIndice(string etiqueta, int total)
    {
        System.Console.Write(etiqueta);
        var valor = System.Console.ReadLine();

        if (!int.TryParse(valor, out var opcion) || opcion < 1 || opcion > total)
        {
            throw new ArgumentException("La opcion seleccionada no es valida.");
        }

        return opcion - 1;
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

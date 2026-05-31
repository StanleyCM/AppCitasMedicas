using AppCitasMedicas.Application.Services;

namespace AppCitasMedicas.Console.Menus;

public class MenuPrincipal
{
    private readonly PacienteService _pacienteService;
    private readonly MedicoService _medicoService;
    private readonly EspecialidadService _especialidadService;
    private readonly CitaService _citaService;

    public MenuPrincipal(
        PacienteService pacienteService,
        MedicoService medicoService,
        EspecialidadService especialidadService,
        CitaService citaService)
    {
        _pacienteService = pacienteService;
        _medicoService = medicoService;
        _especialidadService = especialidadService;
        _citaService = citaService;
    }

    public void Iniciar()
    {
        string? opcion;

        do
        {
            LimpiarPantalla();
            System.Console.WriteLine("=== MENU PRINCIPAL ===");
            System.Console.WriteLine("1. Pacientes");
            System.Console.WriteLine("2. Medicos");
            System.Console.WriteLine("3. Especialidades");
            System.Console.WriteLine("4. Citas");
            System.Console.WriteLine("5. Enviar recordatorios");
            System.Console.WriteLine("0. Salir");
            System.Console.Write("Seleccione una opcion: ");
            opcion = System.Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    new MenuPacientes(_pacienteService).Iniciar();
                    break;
                case "2":
                    new MenuMedicos(_medicoService, _especialidadService).Iniciar();
                    break;
                case "3":
                    new MenuEspecialidades(_especialidadService).Iniciar();
                    break;
                case "4":
                    new MenuCitas(_citaService, _pacienteService, _medicoService).Iniciar();
                    break;
                case "5":
                    EnviarRecordatorios();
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

    private void EnviarRecordatorios()
    {
        try
        {
            var enviados = _citaService.EnviarRecordatorios(DateTime.Now, DateTime.MaxValue);
            MostrarMensaje($"Recordatorios enviados: {enviados}");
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

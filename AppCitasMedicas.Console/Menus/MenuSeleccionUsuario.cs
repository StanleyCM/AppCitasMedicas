using AppCitasMedicas.Application.Services;
using AppCitasMedicas.Domain.Entities;

namespace AppCitasMedicas.Console.Menus;

public class MenuSeleccionUsuario
{
    private readonly PacienteService _pacienteService;
    private readonly MedicoService _medicoService;
    private readonly EspecialidadService _especialidadService;
    private readonly CitaService _citaService;

    public MenuSeleccionUsuario(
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
            System.Console.WriteLine("=== SELECCION DE USUARIO ===");
            System.Console.WriteLine("1. Paciente");
            System.Console.WriteLine("2. Medico");
            System.Console.WriteLine("3. Admin");
            System.Console.WriteLine("0. Salir");
            System.Console.Write("Seleccione una opcion: ");
            opcion = System.Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    EntrarComoPaciente();
                    break;
                case "2":
                    EntrarComoMedico();
                    break;
                case "3":
                    new MenuPrincipal(_pacienteService, _medicoService, _especialidadService, _citaService).Iniciar();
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

    private void EntrarComoPaciente()
    {
        string? opcion;

        do
        {
            LimpiarPantalla();
            System.Console.WriteLine("=== ACCESO PACIENTE ===");
            System.Console.WriteLine("1. Registrarme");
            System.Console.WriteLine("2. Soy paciente registrado");
            System.Console.WriteLine("0. Volver");
            System.Console.Write("Seleccione una opcion: ");
            opcion = System.Console.ReadLine();

            try
            {
                switch (opcion)
                {
                    case "1":
                        var pacienteNuevo = RegistrarPaciente();
                        new MenuPacienteUsuario(_medicoService, _citaService, pacienteNuevo).Iniciar();
                        break;
                    case "2":
                        var paciente = SeleccionarPaciente(_pacienteService.ObtenerTodos());
                        new MenuPacienteUsuario(_medicoService, _citaService, paciente).Iniciar();
                        break;
                    case "0":
                        break;
                    default:
                        MostrarMensaje("Opcion no valida.");
                        break;
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje(ex.Message);
            }
        }
        while (opcion != "0");
    }

    private void EntrarComoMedico()
    {
        try
        {
            var medico = SeleccionarMedico(_medicoService.ObtenerTodos());
            new MenuMedicoUsuario(_citaService, medico).Iniciar();
        }
        catch (Exception ex)
        {
            MostrarMensaje(ex.Message);
        }
    }

    private Paciente RegistrarPaciente()
    {
        System.Console.Write("Nombre: ");
        var nombre = System.Console.ReadLine() ?? string.Empty;
        System.Console.Write("Cedula: ");
        var cedula = System.Console.ReadLine() ?? string.Empty;
        System.Console.Write("Email: ");
        var email = System.Console.ReadLine() ?? string.Empty;
        System.Console.Write("Telefono: ");
        var telefono = System.Console.ReadLine() ?? string.Empty;
        var fechaNacimiento = LeerFechaNacimiento("Fecha de nacimiento (dd/MM/yyyy): ");

        return _pacienteService.Registrar(nombre, cedula, email, telefono, fechaNacimiento);
    }

    private static Paciente SeleccionarPaciente(IReadOnlyList<Paciente> pacientes)
    {
        if (pacientes.Count == 0)
        {
            throw new InvalidOperationException("No hay pacientes registrados.");
        }

        MenuPacientes.MostrarPacientes(pacientes);
        var indice = LeerIndice("Seleccione su paciente: ", pacientes.Count);
        return pacientes[indice];
    }

    private static Medico SeleccionarMedico(IReadOnlyList<Medico> medicos)
    {
        if (medicos.Count == 0)
        {
            throw new InvalidOperationException("No hay medicos registrados.");
        }

        MenuMedicos.MostrarMedicos(medicos);
        var indice = LeerIndice("Seleccione su medico: ", medicos.Count);
        return medicos[indice];
    }

    private static DateTime LeerFechaNacimiento(string etiqueta)
    {
        System.Console.Write(etiqueta);
        var valor = System.Console.ReadLine();

        if (!DateTime.TryParse(valor, out var fecha))
        {
            throw new ArgumentException("La fecha ingresada no tiene un formato valido.");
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

using AppCitasMedicas.Application.Services;
using AppCitasMedicas.Domain.Entities;

namespace AppCitasMedicas.Console.Menus;

public class MenuPacientes
{
    private readonly PacienteService _pacienteService;

    public MenuPacientes(PacienteService pacienteService)
    {
        _pacienteService = pacienteService;
    }

    public void Iniciar()
    {
        string? opcion;

        do
        {
            LimpiarPantalla();
            System.Console.WriteLine("=== PACIENTES ===");
            System.Console.WriteLine("1. Registrar paciente");
            System.Console.WriteLine("2. Listar pacientes");
            System.Console.WriteLine("0. Volver");
            System.Console.Write("Seleccione una opcion: ");
            opcion = System.Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Registrar();
                    break;
                case "2":
                    Listar();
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

    private void Registrar()
    {
        try
        {
            System.Console.Write("Nombre: ");
            var nombre = System.Console.ReadLine() ?? string.Empty;
            System.Console.Write("Cedula: ");
            var cedula = System.Console.ReadLine() ?? string.Empty;
            System.Console.Write("Email: ");
            var email = System.Console.ReadLine() ?? string.Empty;
            System.Console.Write("Telefono: ");
            var telefono = System.Console.ReadLine() ?? string.Empty;
            var fechaNacimiento = LeerFecha("Fecha de nacimiento (dd/MM/yyyy): ");

            var paciente = _pacienteService.Registrar(nombre, cedula, email, telefono, fechaNacimiento);
            MostrarMensaje($"Paciente registrado: {paciente.Nombre}");
        }
        catch (Exception ex)
        {
            MostrarMensaje(ex.Message);
        }
    }

    private void Listar()
    {
        var pacientes = _pacienteService.ObtenerTodos();
        System.Console.WriteLine();
        MostrarPacientes(pacientes);
        Pausar();
    }

    internal static void MostrarPacientes(IReadOnlyList<Paciente> pacientes)
    {
        if (pacientes.Count == 0)
        {
            System.Console.WriteLine("No hay pacientes registrados.");
            return;
        }

        for (var i = 0; i < pacientes.Count; i++)
        {
            var paciente = pacientes[i];
            System.Console.WriteLine($"{i + 1}. {paciente.Nombre} | Cedula: {paciente.Cedula} | Email: {paciente.Email}");
        }
    }

    private static DateTime LeerFecha(string etiqueta)
    {
        System.Console.Write(etiqueta);
        var valor = System.Console.ReadLine();

        if (!DateTime.TryParse(valor, out var fecha))
        {
            throw new ArgumentException("La fecha ingresada no tiene un formato valido.");
        }

        return fecha;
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

using AppCitasMedicas.Application.Services;
using AppCitasMedicas.Domain.Entities;

namespace AppCitasMedicas.Console.Menus;

public class MenuEspecialidades
{
    private readonly EspecialidadService _especialidadService;

    public MenuEspecialidades(EspecialidadService especialidadService)
    {
        _especialidadService = especialidadService;
    }

    public void Iniciar()
    {
        string? opcion;

        do
        {
            LimpiarPantalla();
            System.Console.WriteLine("=== ESPECIALIDADES ===");
            System.Console.WriteLine("1. Registrar especialidad");
            System.Console.WriteLine("2. Listar especialidades");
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
            System.Console.Write("Descripcion: ");
            var descripcion = System.Console.ReadLine() ?? string.Empty;

            var especialidad = _especialidadService.Registrar(nombre, descripcion);
            MostrarMensaje($"Especialidad registrada: {especialidad.Nombre}");
        }
        catch (Exception ex)
        {
            MostrarMensaje(ex.Message);
        }
    }

    private void Listar()
    {
        var especialidades = _especialidadService.ObtenerTodas();
        System.Console.WriteLine();
        MostrarEspecialidades(especialidades);
        Pausar();
    }

    internal static void MostrarEspecialidades(IReadOnlyList<Especialidad> especialidades)
    {
        if (especialidades.Count == 0)
        {
            System.Console.WriteLine("No hay especialidades registradas.");
            return;
        }

        for (var i = 0; i < especialidades.Count; i++)
        {
            var especialidad = especialidades[i];
            System.Console.WriteLine($"{i + 1}. {especialidad.Nombre} - {especialidad.Descripcion}");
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

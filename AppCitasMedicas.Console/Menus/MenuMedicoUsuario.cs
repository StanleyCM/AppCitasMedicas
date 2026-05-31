using AppCitasMedicas.Application.Services;
using AppCitasMedicas.Domain.Entities;

namespace AppCitasMedicas.Console.Menus;

public class MenuMedicoUsuario
{
    private readonly CitaService _citaService;
    private readonly Medico _medico;

    public MenuMedicoUsuario(CitaService citaService, Medico medico)
    {
        _citaService = citaService;
        _medico = medico;
    }

    public void Iniciar()
    {
        string? opcion;

        do
        {
            LimpiarPantalla();
            System.Console.WriteLine($"=== MENU MEDICO: {_medico.Nombre} ===");
            System.Console.WriteLine("1. Consultar mis citas");
            System.Console.WriteLine("0. Volver");
            System.Console.Write("Seleccione una opcion: ");
            opcion = System.Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    ConsultarMisCitas();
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

    private void ConsultarMisCitas()
    {
        try
        {
            MenuCitas.MostrarCitas(_citaService.ConsultarPorMedico(_medico.Id));
            Pausar();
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

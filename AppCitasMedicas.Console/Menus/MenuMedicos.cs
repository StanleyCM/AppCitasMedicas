using AppCitasMedicas.Application.Services;
using AppCitasMedicas.Domain.Entities;

namespace AppCitasMedicas.Console.Menus;

public class MenuMedicos
{
    private readonly MedicoService _medicoService;
    private readonly EspecialidadService _especialidadService;

    public MenuMedicos(MedicoService medicoService, EspecialidadService especialidadService)
    {
        _medicoService = medicoService;
        _especialidadService = especialidadService;
    }

    public void Iniciar()
    {
        string? opcion;

        do
        {
            LimpiarPantalla();
            System.Console.WriteLine("=== MEDICOS ===");
            System.Console.WriteLine("1. Registrar medico");
            System.Console.WriteLine("2. Listar medicos");
            System.Console.WriteLine("3. Asignar medico a especialidad");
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
                case "3":
                    AsignarEspecialidad();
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
            var especialidades = _especialidadService.ObtenerTodas();
            var especialidadId = SeleccionarEspecialidad(especialidades);

            System.Console.Write("Nombre: ");
            var nombre = System.Console.ReadLine() ?? string.Empty;
            System.Console.Write("Licencia: ");
            var licencia = System.Console.ReadLine() ?? string.Empty;
            System.Console.Write("Email: ");
            var email = System.Console.ReadLine() ?? string.Empty;

            var medico = _medicoService.Registrar(nombre, licencia, email, especialidadId);
            MostrarMensaje($"Medico registrado: {medico.Nombre}");
        }
        catch (Exception ex)
        {
            MostrarMensaje(ex.Message);
        }
    }

    private void Listar()
    {
        var medicos = _medicoService.ObtenerTodos();
        System.Console.WriteLine();
        MostrarMedicos(medicos);
        Pausar();
    }

    private void AsignarEspecialidad()
    {
        try
        {
            var medicoId = SeleccionarMedico(_medicoService.ObtenerTodos());
            var especialidadId = SeleccionarEspecialidad(_especialidadService.ObtenerTodas());
            _medicoService.AsignarEspecialidad(medicoId, especialidadId);
            MostrarMensaje("Especialidad asignada correctamente.");
        }
        catch (Exception ex)
        {
            MostrarMensaje(ex.Message);
        }
    }

    internal static void MostrarMedicos(IReadOnlyList<Medico> medicos)
    {
        if (medicos.Count == 0)
        {
            System.Console.WriteLine("No hay medicos registrados.");
            return;
        }

        for (var i = 0; i < medicos.Count; i++)
        {
            var medico = medicos[i];
            System.Console.WriteLine($"{i + 1}. {medico.Nombre} | Licencia: {medico.Licencia} | Especialidad: {medico.Especialidad.Nombre}");
        }
    }

    internal static Guid SeleccionarMedico(IReadOnlyList<Medico> medicos)
    {
        if (medicos.Count == 0)
        {
            throw new InvalidOperationException("No hay medicos registrados.");
        }

        MostrarMedicos(medicos);
        var indice = LeerIndice("Seleccione un medico: ", medicos.Count);
        return medicos[indice].Id;
    }

    private static Guid SeleccionarEspecialidad(IReadOnlyList<Especialidad> especialidades)
    {
        if (especialidades.Count == 0)
        {
            throw new InvalidOperationException("Debe registrar una especialidad antes de registrar medicos.");
        }

        MenuEspecialidades.MostrarEspecialidades(especialidades);
        var indice = LeerIndice("Seleccione una especialidad: ", especialidades.Count);
        return especialidades[indice].Id;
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

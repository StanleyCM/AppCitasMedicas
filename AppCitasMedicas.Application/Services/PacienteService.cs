using AppCitasMedicas.Domain.Entities;
using AppCitasMedicas.Domain.Interfaces;
using AppCitasMedicas.Domain.Shared;

namespace AppCitasMedicas.Application.Services;

public class PacienteService
{
    private readonly IPacienteRepository _pacienteRepository;

    public PacienteService(IPacienteRepository pacienteRepository)
    {
        _pacienteRepository = pacienteRepository;
    }

    public Paciente Registrar(string nombre, string cedula, string email, string telefono, DateTime fechaNacimiento)
    {
        Validador.ValidarTextoObligatorio(nombre, "Nombre");
        Validador.ValidarTextoObligatorio(cedula, "Cedula");
        Validador.ValidarEmail(email);
        Validador.ValidarTelefono(telefono);
        Validador.ValidarFechaNacimiento(fechaNacimiento);

        var paciente = new Paciente(nombre.Trim(), cedula.Trim(), email.Trim(), telefono.Trim(), fechaNacimiento);
        _pacienteRepository.Agregar(paciente);
        return paciente;
    }

    public Paciente ObtenerPorId(Guid id)
    {
        return _pacienteRepository.ObtenerPorId(id)
            ?? throw new InvalidOperationException("El paciente indicado no existe.");
    }

    public IReadOnlyList<Paciente> ObtenerTodos()
    {
        return _pacienteRepository.ObtenerTodos();
    }
}

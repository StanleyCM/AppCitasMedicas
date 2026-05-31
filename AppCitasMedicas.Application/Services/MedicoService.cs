using AppCitasMedicas.Domain.Entities;
using AppCitasMedicas.Domain.Interfaces;
using AppCitasMedicas.Domain.Shared;

namespace AppCitasMedicas.Application.Services;

public class MedicoService
{
    private readonly IMedicoRepository _medicoRepository;
    private readonly IEspecialidadRepository _especialidadRepository;

    public MedicoService(IMedicoRepository medicoRepository, IEspecialidadRepository especialidadRepository)
    {
        _medicoRepository = medicoRepository;
        _especialidadRepository = especialidadRepository;
    }

    public Medico Registrar(string nombre, string licencia, string email, Guid especialidadId)
    {
        Validador.ValidarTextoObligatorio(nombre, "Nombre");
        Validador.ValidarTextoObligatorio(licencia, "Licencia");
        Validador.ValidarEmail(email);

        var especialidad = ObtenerEspecialidad(especialidadId);
        var medico = new Medico(nombre.Trim(), licencia.Trim(), email.Trim(), especialidad);
        _medicoRepository.Agregar(medico);
        return medico;
    }

    public void AsignarEspecialidad(Guid medicoId, Guid especialidadId)
    {
        var medico = ObtenerPorId(medicoId);
        var especialidad = ObtenerEspecialidad(especialidadId);
        medico.AsignarEspecialidad(especialidad);
    }

    public Medico ObtenerPorId(Guid id)
    {
        return _medicoRepository.ObtenerPorId(id)
            ?? throw new InvalidOperationException("El medico indicado no existe.");
    }

    public IReadOnlyList<Medico> ObtenerTodos()
    {
        return _medicoRepository.ObtenerTodos();
    }

    private Especialidad ObtenerEspecialidad(Guid especialidadId)
    {
        return _especialidadRepository.ObtenerPorId(especialidadId)
            ?? throw new InvalidOperationException("La especialidad indicada no existe.");
    }
}

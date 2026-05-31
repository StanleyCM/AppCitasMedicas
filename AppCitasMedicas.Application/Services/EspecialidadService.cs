using AppCitasMedicas.Domain.Entities;
using AppCitasMedicas.Domain.Interfaces;
using AppCitasMedicas.Domain.Shared;

namespace AppCitasMedicas.Application.Services;

public class EspecialidadService
{
    private readonly IEspecialidadRepository _especialidadRepository;

    public EspecialidadService(IEspecialidadRepository especialidadRepository)
    {
        _especialidadRepository = especialidadRepository;
    }

    public Especialidad Registrar(string nombre, string descripcion)
    {
        Validador.ValidarTextoObligatorio(nombre, "Nombre");
        Validador.ValidarTextoObligatorio(descripcion, "Descripcion");

        var especialidad = new Especialidad(nombre.Trim(), descripcion.Trim());
        _especialidadRepository.Agregar(especialidad);
        return especialidad;
    }

    public Especialidad ObtenerPorId(Guid id)
    {
        return _especialidadRepository.ObtenerPorId(id)
            ?? throw new InvalidOperationException("La especialidad indicada no existe.");
    }

    public IReadOnlyList<Especialidad> ObtenerTodas()
    {
        return _especialidadRepository.ObtenerTodos();
    }
}

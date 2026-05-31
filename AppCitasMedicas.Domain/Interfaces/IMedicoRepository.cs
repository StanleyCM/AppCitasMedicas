using AppCitasMedicas.Domain.Entities;

namespace AppCitasMedicas.Domain.Interfaces;

public interface IMedicoRepository
{
    void Agregar(Medico medico);
    Medico? ObtenerPorId(Guid id);
    IReadOnlyList<Medico> ObtenerTodos();
}

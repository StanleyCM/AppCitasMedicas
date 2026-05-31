using AppCitasMedicas.Domain.Entities;
using AppCitasMedicas.Domain.Interfaces;

namespace AppCitasMedicas.Console.Repositories;

public class MedicoRepository : IMedicoRepository
{
    private readonly List<Medico> _medicos = [];

    public void Agregar(Medico medico)
    {
        _medicos.Add(medico);
    }

    public Medico? ObtenerPorId(Guid id)
    {
        return _medicos.FirstOrDefault(medico => medico.Id == id);
    }

    public IReadOnlyList<Medico> ObtenerTodos()
    {
        return _medicos;
    }
}

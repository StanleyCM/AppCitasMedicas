namespace AppCitasMedicas.Domain.Entities;

public class Especialidad
{
    public Especialidad(string nombre, string descripcion)
    {
        Id = Guid.NewGuid();
        Nombre = nombre;
        Descripcion = descripcion;
    }

    public Guid Id { get; }
    public string Nombre { get; private set; }
    public string Descripcion { get; private set; }
}

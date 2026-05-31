namespace AppCitasMedicas.Domain.Entities;

public class Medico
{
    public Medico(string nombre, string licencia, string email, Especialidad especialidad)
    {
        Id = Guid.NewGuid();
        Nombre = nombre;
        Licencia = licencia;
        Email = email;
        Especialidad = especialidad;
    }

    public Guid Id { get; }
    public string Nombre { get; private set; }
    public string Licencia { get; private set; }
    public string Email { get; private set; }
    public Especialidad Especialidad { get; private set; }

    public void AsignarEspecialidad(Especialidad especialidad)
    {
        Especialidad = especialidad;
    }
}

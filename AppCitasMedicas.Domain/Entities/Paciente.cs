namespace AppCitasMedicas.Domain.Entities;

public class Paciente
{
    public Paciente(string nombre, string cedula, string email, string telefono, DateTime fechaNacimiento)
    {
        Id = Guid.NewGuid();
        Nombre = nombre;
        Cedula = cedula;
        Email = email;
        Telefono = telefono;
        FechaNacimiento = fechaNacimiento;
    }

    public Guid Id { get; }
    public string Nombre { get; private set; }
    public string Cedula { get; private set; }
    public string Email { get; private set; }
    public string Telefono { get; private set; }
    public DateTime FechaNacimiento { get; private set; }
}

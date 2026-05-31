using System.Net.Mail;
using System.Text.RegularExpressions;

namespace AppCitasMedicas.Domain.Shared;

// DRY: las validaciones comunes viven en un solo lugar para no repetirlas en servicios o menus.
public static class Validador
{
    public static void ValidarTextoObligatorio(string valor, string nombreCampo)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new ArgumentException($"El campo {nombreCampo} es obligatorio.");
        }
    }

    public static void ValidarEmail(string email)
    {
        ValidarTextoObligatorio(email, "Email");

        try
        {
            _ = new MailAddress(email);
        }
        catch (FormatException)
        {
            throw new ArgumentException("El email no tiene un formato valido.");
        }
    }

    public static void ValidarTelefono(string telefono)
    {
        ValidarTextoObligatorio(telefono, "Telefono");

        if (!Regex.IsMatch(telefono, @"^[0-9+\-\s()]{7,20}$"))
        {
            throw new ArgumentException("El telefono no tiene un formato valido.");
        }
    }

    public static void ValidarFechaFutura(DateTime fecha, string nombreCampo)
    {
        if (fecha <= DateTime.Now)
        {
            throw new ArgumentException($"El campo {nombreCampo} debe ser una fecha futura.");
        }
    }

    public static void ValidarFechaNacimiento(DateTime fechaNacimiento)
    {
        if (fechaNacimiento >= DateTime.Today)
        {
            throw new ArgumentException("La fecha de nacimiento debe ser anterior a hoy.");
        }
    }
}

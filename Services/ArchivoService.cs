using System.Text;
using TallerSemana3.Models;

namespace TallerSemana3.Services;

public class ArchivoService
{
    public string Guardar(Contacto c, decimal iess)
    {
        string ruta = Path.Combine(FileSystem.AppDataDirectory, "contacto.txt");

        StringBuilder sb = new();

        sb.AppendLine("=== CONTACTO ===");
        sb.AppendLine($"Tipo ID: {c.TipoIdentificacion}");
        sb.AppendLine($"Identificación: {c.Identificacion}");
        sb.AppendLine($"Nombres: {c.Nombres}");
        sb.AppendLine($"Apellidos: {c.Apellidos}");
        sb.AppendLine($"Fecha: {c.FechaNacimiento.ToShortDateString()}");
        sb.AppendLine($"Correo: {c.Correo}");
        sb.AppendLine($"Salario: {c.Salario}");
        sb.AppendLine($"IESS (9.45%): {iess}");

        File.WriteAllText(ruta, sb.ToString());

        return ruta;
    }
}
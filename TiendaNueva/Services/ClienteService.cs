using System.Reflection;
using TiendaNueva.Models;

namespace TiendaNueva.Services;

public class ClienteService
{
    public static async Task<List<Cliente>> CargarClientesAsync()
    {
        var clientes = new List<Cliente>();
        using var stream = await FileSystem.OpenAppPackageFileAsync("datosClientes.txt");
        using var reader = new StreamReader(stream);

        var reseñasBase = new List<string>
    {
        "Siempre amable y profesional.",
        "Una atención excelente, muy recomendable.",
        "Servicio rápido y personalizado.",
        "Muy simpático/a, me ayudó en todo.",
        "Gran experiencia, repetiré seguro.",
        "Todo perfecto, incluso mejor de lo esperado.",
        "Me sentí escuchado/a y bien atendido/a.",
        "Cliente ejemplar, trato impecable."
    };

        var random = new Random();
        int reseñaIndex = 0;

        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync();
            var parts = line.Split('#');
            if (parts.Length == 6)
            {
                var nombre = parts[1];
                var apellidos = parts[0];

                var cliente = new Cliente
                {
                    Apellidos = apellidos,
                    Nombre = nombre,
                    Ciudad = parts[2],
                    Correo = parts[3],
                    Comentarios = parts[4],
                    EsVIP = parts[5].Trim().ToLower() == "true",

                    Reseña = $"“{reseñasBase[reseñaIndex % reseñasBase.Count]}” – {nombre} {apellidos}",
                    Estrellas = random.Next(3, 6)
                };

                clientes.Add(cliente);
                reseñaIndex++;
            }
        }

        return clientes.OrderBy(c => c.Apellidos).ThenBy(c => c.Nombre).ToList();
    }
}